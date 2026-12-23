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


def red_button_count(image):
    """Count the separate horizontal bands of Fred's red button row."""
    pixels = image.convert("RGBA").load()
    count = 0
    previous = False
    for y in range(image.height):
        red_pixels = 0
        for x in range(image.width):
            r, g, b, a = pixels[x, y]
            if a >= 128 and r >= 130 and r > 1.8 * g and r > 1.8 * b:
                red_pixels += 1
        current = red_pixels >= 3
        if current and not previous:
            count += 1
        previous = current
    return count


def validate_scene_contract(name):
    profile = json.loads((TOOLS / "profiles" / f"{name}.json").read_text(encoding="utf-8"))
    for field in ("rest", "cycle", "stride", "scale"):
        value = profile.get(field)
        if type(value) not in (int, float) or not math.isfinite(value) or value <= 0:
            raise ValueError(f"Invalid profile field '{field}'")
    folder = ROOT / "game/assets/sprites" / name
    scene = (folder / f"{name}.tscn").read_text(encoding="utf-8")
    clips = re.findall(r'^\[sub_resource type="Animation" id="([^"]+)"\]\n(.*?)(?=^\[|\Z)', scene, re.M | re.S)
    expected_clips = {"idle", "walk"}
    if "idleExpressions" in profile:
        expected_clips.update(("idle_front", "idle_back"))
    actions = {action + suffix: duration for suffix in ("", "_front", "_back")
               for action, duration in (("speak", 0.62), ("fear", 1.12), ("surprise", 0.82))} if "mouth" in profile else {}
    expected_clips.update(actions)
    if "depthStride" in profile:
        expected_clips.update(("walk_front", "walk_back"))
    if len(clips) != len(expected_clips) or {clip for clip, _ in clips} != expected_clips:
        raise ValueError(f"Scene must contain exactly {sorted(expected_clips)} animations")
    for clip, block in clips:
        duration = re.search(r'^length = ([^\n]+)$', block, re.M)
        expected = actions.get(clip, profile["cycle" if clip.startswith("walk") else "rest"])
        loop = 0 if clip.startswith(("fear", "surprise")) else 1
        if (f'resource_name = "{clip}"\n' not in block or f"loop_mode = {loop}\n" not in block
                or not duration or not math.isclose(float(duration[1]), expected, rel_tol=1e-7, abs_tol=1e-7)):
            raise ValueError(f"Scene clip '{clip}' has an invalid name, duration or loop mode")
    entries = ["idle", "walk"]
    if "idleExpressions" in profile:
        entries.extend(("idle_front", "idle_back"))
    entries.extend(actions)
    if "depthStride" in profile:
        entries.extend(("walk_front", "walk_back"))
    resources = ", ".join(f'&"{clip}": SubResource("{clip}")' for clip in entries)
    library = '[sub_resource type="AnimationLibrary" id="clips"]\n_data = {' + resources + '}\n'
    if library not in scene or 'libraries = {&"": SubResource("clips")}\n' not in scene:
        raise ValueError("AnimationPlayer library does not expose idle and walk")
    demo = (folder / "demo.tscn").read_text(encoding="utf-8")
    stride = re.search(r'^stride = ([^\n]+)$', demo, re.M)
    if not stride or not math.isclose(float(stride[1]), profile["stride"] * profile["scale"], rel_tol=0, abs_tol=1e-5):
        raise ValueError("Demo stride differs from profile scale and stride")
    if name == "dr_fred":
        if 'left_facing = ExtResource("reverse_torso")' not in scene:
            raise ValueError("Fred missing left-facing coat binding")
        if "long_coat = true" not in scene:
            raise ValueError("Fred requires shin-driven coat deformation")
        # Centres measured on the torso seam and sleeve cap in the source art.
        for side, expected_shoulder, expected_arm in (
            ("R", (93, 121), (51, 57)), ("L", (93, 122), (55, 56))
        ):
            shoulder = [a + b for a, b in zip(profile["torso"], profile["shoulders"][side])]
            if math.dist(shoulder, expected_shoulder) > 3 or math.dist(profile["arms"][side][2:], expected_arm) > 3:
                raise ValueError(f"Fred's {side} shoulder pivot is off the painted sleeve seam")
        with Image.open(folder / "parts/torso.png") as right, Image.open(folder / "parts/torso_reverse.png") as left:
            if right.size != left.size or red_button_count(right) != 0 or red_button_count(left) != 12:
                raise ValueError("Fred coat requires no red buttons on the right and twelve on the left")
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


def check_coat(image, joints, label, errors):
    # Reverse captures are already unmirrored. Sample fabric inside the leg
    # outline, away from black seams and the row of buttons.
    def fabric_patch(x, y, light):
        x, y = round(x), round(y)
        patch = image.crop((x-1, y-1, x+2, y+2)).convert("RGBA")
        return sum(
            alpha >= 128 and ((value >= 115) == light)
            for value, alpha in zip(patch.convert("L").getdata(), patch.getchannel("A").getdata())
        ) >= 6

    for side in ("R", "L"):
        x, y = joints["Foot" + side]
        kx, ky = joints["Shin" + side]
        if not fabric_patch(kx + 0.2 * (x-kx), ky + 0.2 * (y-ky), light=True):
            errors.append(f"{label}: upper shin {side} not covered by the coat")
        # On the upswing, probe the rear edge perpendicular to the shin.
        dx, dy = x - kx, y - ky
        if -dx > 1.5 * dy and not fabric_patch(
            kx + 0.75 * dx - 0.17 * dy, ky + 0.75 * dy + 0.17 * dx, light=True
        ):
            errors.append(f"{label}: raised calf {side} protrudes through the coat")


def check_cuff_overlap(shoe, trouser, joints, side, scale, label, errors):
    # Measure the actual overlap of the two alpha masks, including dark seams.
    # Coordinates are source pixels in the rotating foot's local frame.
    shoe, trouser = shoe.getchannel("A"), trouser.getchannel("A")
    x, y = joints["Foot" + side]
    angle = joints["Foot" + side + "_angle"]
    cosine, sine = math.cos(angle), math.sin(angle)

    def sample(u, v):
        pixel = (round(x + scale * (u*cosine - v*sine)),
                 round(y + scale * (u*sine + v*cosine)))
        return shoe.getpixel(pixel) >= 128, trouser.getpixel(pixel) >= 128

    # Slightly cover the collar at the heel and ankle, with no gap.
    for u in (-28, -8, 12):
        covered = sum(on_shoe and on_trouser for on_shoe, on_trouser in
                      (sample(u, v) for v in range(-30, 30, 2)))
        if not 1 <= covered <= 7:
            errors.append(f"{label}: cuff {side}, x={u}: collar overlap {2*covered}px, expected 2–14px")

    # The lace panel is x=87..137 in the prepared shoe textures, with an
    # ankle pivot at x=55. Preserve its upper surface, including dark laces.
    upper = [sample(u, v) for u in range(32, 83, 3) for v in range(-26, 19, 3)]
    opaque = sum(on_shoe for on_shoe, _ in upper)
    exposed = sum(on_shoe and not on_trouser for on_shoe, on_trouser in upper)
    if not opaque or exposed / opaque < 0.85:
        errors.append(f"{label}: cuff {side}: shoe lace panel visible {exposed}/{opaque}, expected at least 85%")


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
        if name == "wendy":
            # Compare knee positions in the right-facing render. The hidden hip
            # must stay behind the near one whenever the far thigh leads.
            pose = joints[key]
            offset = pose["FarHip_offset"]
            visible = key.startswith("walk") and pose["ShinR"][0] > pose["ShinL"][0] + 0.01
            if (visible and offset >= 0) or (not visible and abs(offset) > 0.01):
                errors.append(f"{key}: unexpected far hip offset {offset}")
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

            if name == "dr_fred":
                check_coat(image, joints[key], label, errors)
            if name == "dr_fred" and key == "idle_00":
                buttons = red_button_count(image)
                expected = 12 if reverse else 0
                if buttons != expected:
                    errors.append(f"{label}: {buttons} visible red buttons, expected {expected}")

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
            if name == "dr_fred":
                with Image.open(folder / f"{key}_foot{side}.png") as shoe, Image.open(folder / f"{key}_trouser{side}.png") as trouser:
                    check_cuff_overlap(shoe, trouser, joints[key], side, profile["scale"], key, errors)
            phase = (int(key[-2:]) + (12 if side == "L" else 0)) % 24
            if profile.get("squareSwingFoot") and key.startswith("walk") and 15 <= phase <= 18:
                pose = joints[key]
                kx, ky = pose["Shin" + side]
                ax, ay = pose["Foot" + side]
                shin = math.atan2(kx - ax, ay - ky)
                error = math.degrees(pose["Foot" + side + "_angle"] - shin)
                if abs(error) > 0.1 or abs(pose.get("Toe" + side + "_flex", 0)) > 0.001:
                    errors.append(f"{key}: {side} swing foot not square, deviation {error:.2f} degrees or bent toes")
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
            if args.id == "dr_fred":
                expected += [f"{key}_{part}{side}.png" for key in KEYS
                             for side in ("R", "L") for part in ("cuff", "trouser")]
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
