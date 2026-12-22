"""Inspect real Godot renders. No source assets or reference data are written."""
import argparse
import json
import math
from pathlib import Path
import re
import subprocess
import tempfile

from PIL import Image, ImageDraw, ImageOps, ImageChops

TOOLS = Path(__file__).resolve().parent
ROOT = TOOLS.parents[1]
FLOOR = 520
KEYS = [f"{clip}_{i:02}" for clip, count in (("idle", 16), ("walk", 24)) for i in range(count)]


def validate_scene_contract(name):
    profile = json.loads((TOOLS / "profiles" / f"{name}.json").read_text(encoding="utf-8"))
    for field in ("rest", "cycle", "stride", "scale"):
        value = profile.get(field)
        if type(value) not in (int, float) or not math.isfinite(value) or value <= 0:
            raise ValueError(f"Invalid profile field '{field}'")
    folder = ROOT / "game/assets/sprites" / name
    scene = (folder / f"{name}.tscn").read_text(encoding="utf-8")
    clips = re.findall(r'^\[sub_resource type="Animation" id="([^"]+)"\]\n(.*?)(?=^\[|\Z)', scene, re.M | re.S)
    if len(clips) != 2 or {clip for clip, _ in clips} != {"idle", "walk"}:
        raise ValueError("Scene must contain exactly idle and walk animations")
    for clip, block in clips:
        duration = re.search(r'^length = ([^\n]+)$', block, re.M)
        expected = profile["rest" if clip == "idle" else "cycle"]
        if (f'resource_name = "{clip}"\n' not in block or "loop_mode = 1\n" not in block
                or not duration or not math.isclose(float(duration[1]), expected, rel_tol=1e-7, abs_tol=1e-7)):
            raise ValueError(f"Scene clip '{clip}' has an invalid name, duration or loop mode")
    library = '[sub_resource type="AnimationLibrary" id="clips"]\n_data = {&"idle": SubResource("idle"), &"walk": SubResource("walk")}\n'
    if library not in scene or 'libraries = {&"": SubResource("clips")}\n' not in scene:
        raise ValueError("AnimationPlayer library does not expose idle and walk")
    demo = (folder / "demo.tscn").read_text(encoding="utf-8")
    stride = re.search(r'^stride = ([^\n]+)$', demo, re.M)
    if not stride or not math.isclose(float(stride[1]), profile["stride"] * profile["scale"], rel_tol=0, abs_tol=1e-5):
        raise ValueError("Demo stride differs from profile scale and stride")
    print(f"OK: {name} idle/walk durations and loops, animation library and demo stride")


def silhouette(mask):
    # Occupied 8 x 8 cells, independent of the character's colour palette.
    small = mask.resize((60, 70), Image.Resampling.BOX)
    return int.from_bytes(small.point(lambda v: 255 if v >= 128 else 0).convert("1").tobytes())


def mask_at(path):
    with Image.open(path) as image:
        return image.getchannel("A").point(lambda a: 255 if a >= 128 else 0)


def check_leg_proportions(parts):
    base = mask_at(parts / "leg.png")
    other = mask_at(parts / "leg_reverse.png")
    if base.size != other.size or not base.getbbox() or not other.getbbox():
        raise SystemExit("Invalid outer leg dimensions")
    if max(abs(a-b) for a,b in zip(base.getbbox(), other.getbbox())) > 2:
        raise SystemExit("Outer leg bounds differ by more than two pixels")
    _, top, _, bottom = base.getbbox()
    for percent in (10, 25, 40, 50, 60, 75, 90):
        row = top + (bottom-top)*percent//100
        span = (0, row, base.width, row+1)
        a, b = [m.crop(span).getbbox() for m in (base, other)]
        if not a or not b or max(abs(a[i]-b[i]) for i in (0, 2)) > 4:
            raise SystemExit(f"Outer leg contour mismatch at {percent}%")


def inspect(folder, name):
    joints = json.loads((folder / "joints.json").read_text())
    reference = json.loads((TOOLS / "bernard-reference.json").read_text())
    profile = json.loads((TOOLS / "profiles" / f"{name}.json").read_text())
    if profile.get("oppositeLeg"):
        check_leg_proportions(ROOT / "game/assets/sprites" / name / "parts")
    errors = []
    floor_error = 0
    contacts = 0
    stance = {"R": [], "L": []}
    toe_stance = {"R": [], "L": []}
    for key in KEYS:
        for reverse in [False, True]:
            label = key + ("_reverse" if reverse else "")
            with Image.open(folder / f"{label}.png") as rendered:
                image = ImageOps.mirror(rendered) if reverse else rendered.copy()
            mask = image.getchannel("A").point(lambda a: 255 if a >= 128 else 0)
            if not reverse:
                forward = image.convert("RGB")
            elif profile.get("oppositeLeg"):
                # Match the thigh region after undoing the global mirror.
                x, y = map(round, joints[key]["Hip"])
                diff = ImageChops.difference(forward, image.convert("RGB"))
                patch = diff.crop((x-55, y, x+55, y+65)).convert("L")
                if patch.point(lambda a: 255 if a > 35 else 0).histogram()[255] < 60:
                    errors.append(f"{key}: outer leg did not change on reversal")

            bounds = mask.getbbox()
            if bounds and abs(bounds[3] - FLOOR) > 1:
                errors.append(f"{label}: silhouette above or below ground")
            if not bounds or min(bounds[:2]) == 0 or bounds[2] == mask.width or bounds[3] == mask.height:
                errors.append(f"{label}: empty or clipped")
                continue
            if name == "bernard" and not reverse:
                target = int(reference[key], 16)
                if (silhouette(mask) ^ target).bit_count() > 5:
                    errors.append(f"{label}: silhouette differs from approved Bernard")
            for joint in ("Hip", "Chest", "Head", "ArmL", "ArmR", "ForearmL", "ForearmR",
                          "ShinL", "ShinR", "FootL", "FootR"):
                x, y = map(round, joints[key][joint])
                if not mask.crop((x-3, y-3, x+4, y+4)).getbbox():
                    errors.append(f"{label}: uncovered joint {joint}")
            # A detached limb can still cover its pivot. Check connectivity too.
            connected = mask.copy()
            seed = tuple(map(round, joints[key]["Chest"]))
            if mask.getbbox() and 0 <= seed[0] < mask.width and 0 <= seed[1] < mask.height and mask.getpixel(seed):
                ImageDraw.floodfill(connected, seed, 0)
                if connected.histogram()[255] > 24:
                    errors.append(f"{label}: detached pixels outside the main silhouette")
        for side in ("R", "L"):
            foot = mask_at(folder / f"{key}_foot{side}.png")
            box = foot.getbbox()
            if not box:
                errors.append(f"{key}: missing foot {side}")
                continue
            phase = (int(key[-2:]) + (12 if side == "L" else 0)) % 24
            if profile.get("toe"):
                toe = "Toe" + side
                flex = joints[key][toe + "_flex"]
                if key.startswith("walk") and 9 <= phase <= 13:
                    toe_stance[side].append(joints[key][toe][0] + phase * profile["stride"] * profile["scale"] / 24)
                    if phase >= 12 and flex < 0.1:
                        errors.append(f"{key}: {side} forefoot stays rigid during push-off")
                elif (key.startswith("idle") or phase < 9 or phase >= 17) and abs(flex) > 0.001:
                    errors.append(f"{key}: {side} forefoot did not straighten")
            if key.startswith("idle") or phase <= 13:
                contacts += 1
                floor_error = max(floor_error, abs(box[3] - FLOOR))
                if abs(box[3] - FLOOR) > 1:
                    errors.append(f"{key}: {side} contact y={box[3]} expected {FLOOR} +/- 1")
            elif box[3] >= FLOOR:
                errors.append(f"{key}: {side} swing intersects floor")
            if key.startswith("walk") and 2 <= phase <= 9:
                contact_band = foot.crop((0, box[3]-8, foot.width, box[3])).getbbox()
                stance[side].append(contact_band[0] + phase * profile["stride"] * profile["scale"] / 24)
    drift = max((max(xs)-min(xs) for xs in stance.values() if xs), default=0)
    if drift > 1.1:
        errors.append(f"flat foot slides by {drift:.2f} px")
    toe_drift = max((max(xs)-min(xs) for xs in toe_stance.values() if xs), default=0)
    if toe_drift > 1.1:
        errors.append(f"forefoot slides by {toe_drift:.2f} px")
    if profile.get("toe"):
        print(f"{name}: forefoot drift {toe_drift:.2f}px")
    print(f"{name}: {len(KEYS)} poses x 2 directions, {contacts} contacts, floor error {floor_error}px, drift {drift:.2f}px")
    if errors:
        raise SystemExit("\n".join(errors[:16]))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("id", type=str.lower)
    parser.add_argument("--godot", type=Path, default=ROOT / "Godot/Godot_v4.8-stable_mono_win64_console.exe")
    parser.add_argument("--output", type=Path, help="Keep the captures in a new directory")
    parser.add_argument("--metadata-only", action="store_true", help="Validate the generated clip contract without Godot")
    args = parser.parse_args()
    if not re.fullmatch("[a-z][a-z0-9_]*", args.id):
        parser.error("Invalid character id")
    try:
        validate_scene_contract(args.id)
        if args.metadata_only:
            return
        with tempfile.TemporaryDirectory() as temp:
            folder = (args.output or Path(temp) / "frames").resolve()
            folder.mkdir(parents=True)
            result = subprocess.run([args.godot, "--path", ROOT / "game", "--disable-vsync",
                                     "--quit-after", "360", "--script", TOOLS / "render.gd",
                                     "--", args.id, folder], timeout=90, check=True,
                                    capture_output=True, text=True)
            if "ERROR:" in result.stderr or "ERROR:" in result.stdout:
                raise ValueError(result.stderr + result.stdout)
            expected = ["joints.json"] + [f"{key}{suffix}.png" for key in KEYS
                                             for suffix in ("", "_reverse", "_footR", "_footL")]
            missing = [file for file in expected if not (folder / file).is_file()]
            if missing:
                raise ValueError(f"Missing Godot captures ({len(missing)}): {', '.join(missing[:8])}")
            inspect(folder, args.id)
    except subprocess.CalledProcessError as error:
        parser.exit(1, f"{args.id}: Godot exited with {error.returncode}\n{error.stderr}\n{error.stdout}\n")
    except subprocess.TimeoutExpired:
        parser.exit(1, f"{args.id}: Godot render timed out after 90 seconds\n")
    except (OSError, ValueError, KeyError, TypeError) as error:
        parser.exit(1, f"{args.id}: {error}\n")


if __name__ == "__main__":
    main()
