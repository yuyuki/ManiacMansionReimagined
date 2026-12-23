"""Verify the profile pipelines in a temporary workspace. No Godot or repository writes."""
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

from PIL import Image


ROOT = Path(__file__).resolve().parents[1]
PROFILES = ("bernard", "dave", "jeff", "michael", "razor", "dr_fred", "nurse_edna", "weird_ed", "syd", "wendy", "sandy")
TENTACLES = ("green_tentacle", "purple_tentacle")
SPRITES = Path("game/assets/sprites")
TOOLS = Path("tools/sprite")


def run(workspace, tool, name, *options, failure=None):
    executable = "node" if tool.endswith(".mjs") else sys.executable
    result = subprocess.run([executable, str(TOOLS / tool), name, *options], cwd=workspace,
                            capture_output=True, text=True, timeout=120)
    output = result.stdout + result.stderr
    if failure is None:
        if result.returncode:
            raise AssertionError(f"{name} {tool}: {output}")
    elif result.returncode == 0 or failure not in output:
        raise AssertionError(f"{name} {tool}: expected refusal '{failure}', got {output}")


def snapshot(workspace, name, include_mtime=False):
    folder = workspace / SPRITES / name
    files = [folder / "orientation_demo.tscn", folder / "idle_demo.tscn", folder / f"{name}.tscn",
             *sorted((folder / "parts").glob("*.png"))]
    if name not in TENTACLES:
        files.append(folder / "demo.tscn")
    return {path.relative_to(folder): (hashlib.sha256(path.read_bytes()).digest(), path.stat().st_mtime_ns if include_mtime else None)
            for path in files}


def check(condition, message):
    if not condition:
        raise AssertionError(message)
    print(f"OK: {message}")


def verify(workspace, name):
    run(workspace, "prepare_parts.py", name, "--verify")
    run(workspace, "build.mjs", name, "--verify")
    if name not in TENTACLES:
        run(workspace, "check.py", name, "--metadata-only")


def generate(workspace, name):
    run(workspace, "prepare_parts.py", name)
    run(workspace, "build.mjs", name)


def invalid_profile(workspace, field, modify, tool, diagnostic, name="dave"):
    path = workspace / TOOLS / "profiles" / f"{name}.json"
    original = path.read_bytes()
    before = snapshot(workspace, name, include_mtime=True)
    try:
        profile = json.loads(original)
        modify(profile)
        path.write_text(json.dumps(profile), encoding="utf-8")
        run(workspace, tool, name, failure=diagnostic)
        check(snapshot(workspace, name, include_mtime=True) == before, f"Invalid {field} refused before writing derivatives")
    finally:
        path.write_bytes(original)


def inspect_cast_views(workspace, name, profile):
    folder = workspace / SPRITES / name
    # Expected height follows the existing rest rig, with the head's opaque
    # top replacing any transparent atlas margin. Tentacles have no leg rig.
    if name in TENTACLES:
        expected_height = 680
    else:
        with Image.open(folder / "parts/head.png") as head:
            head_top = head.getchannel("A").point(lambda a: 255 if a >= 128 else 0).getbbox()[1]
        expected_height = (2 * profile["segment"] + profile["footDepth"] - 2 + 55
                           - profile["headOffset"][1] + profile["head"][1] - head_top)
    for direction, view in profile["orientationViews"].items():
        with Image.open(folder / "parts" / f"{view['part']}.png") as image:
            alpha = image.getchannel("A")
            mask = alpha.point(lambda a: 255 if a >= 128 else 0)
            left, top, right, bottom = mask.getbbox()
            support = mask.crop((0, bottom - max(1, round((bottom - top) * 0.05)), image.width, bottom))
            support_left, _, support_right, _ = support.getbbox()
            check(image.mode == "RGBA" and alpha.getextrema() == (0, 255)
                  and left > 0 and top > 0 and right < image.width and bottom < image.height
                  and abs((bottom - top - expected_height) * profile["scale"]) <= 1
                  and abs(view["ground"][0] - (support_left + support_right) / 2) <= 2
                  and abs(view["ground"][1] - bottom) <= 1,
                  f"{name} {direction}: transparent silhouette at rest height, support pivot")
    demo = (folder / "orientation_demo.tscn").read_text(encoding="utf-8")
    check(all(f'[node name="{direction}"' in demo for direction in ("Front", "Right", "Back", "Left")),
          f"{name}: all four directions exposed in F6")
    if name in TENTACLES:
        check(demo.count('texture = ExtResource("right")') == 2 and 'type="PackedScene"' not in demo,
              f"{name}: profile mirror uses the same base texture")


def inspect_cast_idle(workspace, name, profile):
    folder = workspace / SPRITES / name
    expected = {}
    if name not in (*TENTACLES, "syd", "weird_ed", "nurse_edna"):
        expected = {"head_blink": "head", "front_blink": "front_idle"}
        if name in ("razor", "wendy"):
            expected["head_reverse_blink"] = "head_reverse"
    check({p.stem for p in (folder / "parts").glob("*_blink.png")} == set(expected),
          f"{name}: blink variants only where eyes are visible")
    for closed, opened in expected.items():
        with Image.open(folder / "parts" / f"{opened}.png") as base, \
                Image.open(folder / "parts" / f"{closed}.png") as blink:
            check(base.size == blink.size and base.getchannel("A").tobytes() == blink.getchannel("A").tobytes()
                  and base.tobytes() != blink.tobytes(), f"{name} {closed}: stable canvas and silhouette")
            bottom = max(y for eye in profile["variants"][closed]["eyelids"] for _, y in eye["outline"]) + 8
            lower = (0, bottom, base.width, base.height)
            check(bottom < base.height and base.crop(lower).tobytes() == blink.crop(lower).tobytes(),
                  f"{name} {closed}: unchanged below eyelids")


def inspect_cutouts(workspace):
    # Reference landmarks inside the painted shapes and the narrow paper gaps.
    # Keep these independent of the flood-fill seeds in the editable profiles.
    for name, direction, gaps, details in (
        ("dave", "front", [(72, 884), (378, 885), (100, 915), (345, 911)], [(92, 886), (355, 884)]),
        ("michael", "front", [(63, 909), (361, 910)], [(84, 915), (342, 915)]),
        ("nurse_edna", "front", [(62, 762), (416, 764)], [(110, 157), (216, 749)]),
        ("razor", "front", [], [(103, 275)]),
        ("jeff", "back", [], [(205, 31), (311, 54)]),
    ):
        with Image.open(workspace / SPRITES / name / "parts" / f"{direction}_idle.png") as image:
            alpha = image.getchannel("A")
            for point in gaps:
                check(alpha.getpixel(point) < 32, f"{name} {direction}: transparent gap at {point}")
            for point in details:
                check(alpha.getpixel(point) > 224, f"{name} {direction}: opaque detail at {point}")


def main():
    with tempfile.TemporaryDirectory(prefix="maniac-sprite-pipeline-") as temp:
        workspace = Path(temp)
        (workspace / TOOLS / "profiles").mkdir(parents=True)
        for tool in ("prepare_parts.py", "build.mjs", "check.py"):
            shutil.copy2(ROOT / TOOLS / tool, workspace / TOOLS / tool)
        (workspace / SPRITES / "references").mkdir(parents=True)
        for name in (*PROFILES, *TENTACLES):
            profile_path = ROOT / TOOLS / "profiles" / f"{name}.json"
            profile = json.loads(profile_path.read_text(encoding="utf-8"))
            shutil.copy2(profile_path, workspace / TOOLS / "profiles" / f"{name}.json")
            if name not in TENTACLES:
                shutil.copytree(ROOT / SPRITES / "references" / f"{name}_sources",
                                workspace / SPRITES / "references" / f"{name}_sources")
            for sheet in {variant["sheet"] for variant in profile["variants"].values() if "sheet" in variant}:
                shutil.copy2(ROOT / SPRITES / "references" / sheet, workspace / SPRITES / "references" / sheet)
            shutil.copytree(ROOT / SPRITES / name, workspace / SPRITES / name)
            before = snapshot(workspace, name, include_mtime=True)
            verify(workspace, name)
            check(snapshot(workspace, name, include_mtime=True) == before, f"{name} delivered derivatives reproducible without writes")
            generate(workspace, name)
            first = snapshot(workspace, name)
            verify(workspace, name)
            generate(workspace, name)
            check(snapshot(workspace, name) == first, f"{name} repeated regeneration identical")
            inspect_cast_idle(workspace, name, profile)
            if name != "bernard":
                inspect_cast_views(workspace, name, profile)

        inspect_cutouts(workspace)
        invalid_profile(workspace, "mouth outside face", lambda p: p["mouth"]["front"].__setitem__(2, 9999),
                        "build.mjs", "invalid profile field 'mouth.front'")
        invalid_profile(workspace, "missing reverse mouth", lambda p: p["mouth"].pop("head_reverse"),
                        "build.mjs", "invalid profile field 'mouth.head_reverse'", name="razor")
        invalid_profile(workspace, "missing left blink", lambda p: p["variants"].pop("head_reverse_blink"),
                        "prepare_parts.py", "Part names: missing=['head_reverse_blink']", name="wendy")
        invalid_profile(workspace, "wrong left blink source", lambda p: p["variants"]["head_reverse_blink"].update({"from": "head"}),
                        "prepare_parts.py", "invalid eyelid source", name="razor")
        invalid_profile(workspace, "blink behind opaque glasses", lambda p: p["idleExpressions"].update(blinkStart=1),
                        "build.mjs", "invalid profile field 'idleExpressions.opaqueGlasses'", name="syd")
        invalid_profile(workspace, "blink behind opaque glasses", lambda p: p["idleExpressions"].update(blinkStart=1),
                        "prepare_parts.py", "Blink timing incompatible with opaque glasses", name="syd")
        invalid_profile(workspace, "moving base", lambda p: p.update(breathRow=690),
                        "build.mjs", "invalid profile field 'breathRow'", name="purple_tentacle")
        invalid_profile(workspace, "invalid pale hair region", lambda p: p["variants"]["front_idle"].update(paleHairUntil=700),
                        "prepare_parts.py", "invalid pale hair row", name="dr_fred")
        invalid_profile(workspace, "orientation sheet outside own reference", lambda p: p["variants"]["front_idle"].update(sheet="../other.png"),
                        "prepare_parts.py", "invalid orientation sheet")
        invalid_profile(workspace, "sheet background seed outside crop", lambda p: p["variants"]["front_idle"].update(holes=[[0, 0]]),
                        "prepare_parts.py", "invalid background hole")
        invalid_profile(workspace, "sheet shadow row outside crop", lambda p: p["variants"]["front_idle"].update(shadowFrom=0),
                        "prepare_parts.py", "invalid shadow row")
        invalid_profile(workspace, "sheet landmarks with reversed destination", lambda p: p["variants"]["front_idle"].update(landmarks=[[210, 400], [240, 300]]),
                        "prepare_parts.py", "invalid verticalFit")
        invalid_profile(workspace, "leg split outside silhouette", lambda p: p["legSplit"].update(front=[0, 1]),
                        "build.mjs", "invalid profile field 'legSplit.front'", name="dave")
        invalid_profile(workspace, "nonpositive hop", lambda p: p["hop"].update(cycle=0),
                        "build.mjs", "invalid profile field 'hop.cycle'", name="green_tentacle")
        invalid_profile(workspace, "tentacle expressions in direct scene generation", lambda p: p.update(idleExpressions={}),
                        "build.mjs", "invalid profile field 'idleExpressions'", name="green_tentacle")
        invalid_profile(workspace, "tentacle missing profile", lambda p: p["orientationViews"].pop("right"),
                        "prepare_parts.py", "Orientation views require front, back and right", name="green_tentacle")
        invalid_profile(workspace, "tentacle missing scene profile", lambda p: p["orientationViews"].pop("right"),
                        "build.mjs", "invalid profile field 'orientationViews'", name="purple_tentacle")
        invalid_profile(workspace, "tentacle base anchor outside texture", lambda p: p["orientationViews"]["right"].update(ground=[9999, 0]),
                        "build.mjs", "invalid profile field 'orientationViews.right.ground'", name="green_tentacle")

        for name in ("syd", "wendy"):
            invalid_profile(workspace, f"{name} missing left head", lambda p: p["variants"].pop("head_reverse"),
                            "prepare_parts.py", "Part names: missing=['head_reverse']", name=name)
        invalid_profile(workspace, "negative hip separation", lambda p: p.update(farHipOffset=-1),
                        "build.mjs", "invalid profile field 'farHipOffset'", name="wendy")
        invalid_profile(workspace, "inverted kneecap weights", lambda p: p["kneeWeights"].update(front=[0.2, 0.8]),
                        "build.mjs", "invalid profile field 'kneeWeights.front'", name="wendy")
        invalid_profile(workspace, "rear hip weight above one", lambda p: p["hipProfile"][0][1].append(1.1),
                        "build.mjs", "invalid profile field 'hipProfile[0].rear'", name="sandy")
        invalid_profile(workspace, "non-numeric arm angle", lambda p: p.update(walkArmAngle="forward"),
                        "build.mjs", "invalid profile field 'walkArmAngle'", name="sandy")
        for field in ("neckFade", "shoulderFade"):
            invalid_profile(workspace, f"inverted {field}", lambda p: p.update({field: [80, 40]}),
                            "build.mjs", f"invalid profile field '{field}'", name="sandy")
        invalid_profile(workspace, "inverted calf weights", lambda p: p.update(calfBlend=[0.6, 0.8, 0.1]),
                        "build.mjs", "invalid profile field 'calfBlend'", name="sandy")
        invalid_profile(workspace, "separate boots on the integrated leg", lambda p: p.update(integratedFeet=False),
                        "prepare_parts.py", "Part names: missing=['shoe', 'shoe_left']", name="weird_ed")
        invalid_profile(workspace, "walk duration", lambda p: p.update(cycle=0), "build.mjs", "invalid profile field 'cycle'")
        invalid_profile(workspace, "shoulder geometry", lambda p: p["shoulders"].update(L=[None, -258]),
                        "build.mjs", "invalid profile field 'shoulders.L'")
        invalid_profile(workspace, "crop", lambda p: p["crops"]["torso"].__setitem__(2, p["atlas"][0] + 1),
                        "prepare_parts.py", "Invalid crop: torso")
        invalid_profile(workspace, "variant dependency", lambda p: p["variants"]["leg_left"].update({"from": "missing"}),
                        "prepare_parts.py", "unknown or forward from dependency")
        invalid_profile(workspace, "missing orientation", lambda p: p["orientationViews"].pop("back"),
                        "prepare_parts.py", "Orientation views require front and back", name="bernard")
        invalid_profile(workspace, "empty orientations", lambda p: p.update(orientationViews={}),
                        "prepare_parts.py", "Orientation views require front and back", name="bernard")
        invalid_profile(workspace, "expressions without orientations", lambda p: p.pop("orientationViews"),
                        "prepare_parts.py", "Idle expressions require orientation views", name="bernard")
        invalid_profile(workspace, "incorrect orientation part", lambda p: p["orientationViews"]["front"].update(part="back_idle"),
                        "prepare_parts.py", "Invalid orientation part: front", name="bernard")
        invalid_profile(workspace, "orientation pivot", lambda p: p["orientationViews"]["front"].update(ground=[0, 0]),
                        "prepare_parts.py", "Invalid ground anchor: front", name="bernard")
        invalid_profile(workspace, "missing scene orientation", lambda p: p["orientationViews"].pop("back"),
                        "build.mjs", "invalid profile field 'orientationViews'", name="bernard")
        invalid_profile(workspace, "null scene pivot", lambda p: p["orientationViews"]["front"].update(ground=None),
                        "build.mjs", "invalid profile field 'orientationViews.front.ground'", name="bernard")
        invalid_profile(workspace, "orientation scene pivot", lambda p: p["orientationViews"]["back"].update(ground=[182, -1]),
                        "build.mjs", "invalid profile field 'orientationViews.back.ground'", name="bernard")
        for pivot in ([182, 9999], [364, 1454]):
            invalid_profile(workspace, f"out-of-bounds scene pivot {pivot}",
                            lambda p: p["orientationViews"]["front"].update(ground=pivot),
                            "build.mjs", "invalid profile field 'orientationViews.front.ground'", name="bernard")
        for rows in ([[300, 400], [200, 500]], [[300, 400], [500, 300]], [[1500, 900]]):
            invalid_profile(workspace, f"invalid landmark order or extent {rows}",
                            lambda p: p["variants"]["front_idle"].update(verticalFit=rows),
                            "prepare_parts.py", "Variant front_idle: invalid verticalFit", name="bernard")
        invalid_profile(workspace, "blink exceeds idle loop", lambda p: p["idleExpressions"].update(blinkStart=3),
                        "build.mjs", "invalid profile field 'idleExpressions.blinkDuration'", name="bernard")
        invalid_profile(workspace, "eyelid coordinate outside texture",
                        lambda p: p["variants"]["front_blink"]["eyelids"][0]["outline"].append([9999, 9999]),
                        "prepare_parts.py", "Variant front_blink: invalid eyelid coordinates", name="bernard")

        bernard = workspace / SPRITES / "bernard"
        for opened, closed in (("head", "head_blink"), ("front_idle", "front_blink")):
            with Image.open(bernard / "parts" / f"{opened}.png") as base, \
                    Image.open(bernard / "parts" / f"{closed}.png") as blink:
                check(base.size == blink.size and base.getchannel("A").tobytes() == blink.getchannel("A").tobytes()
                      and base.tobytes() != blink.tobytes(),
                      f"Bernard {closed}: stable canvas and silhouette with changed eyes")
                if opened == "front_idle":
                    check(base.crop((0, 300, base.width, base.height)).tobytes()
                          == blink.crop((0, 300, blink.width, blink.height)).tobytes(),
                          "Bernard front blink leaves the torso and both feet unchanged")
        for orientation in ("front", "back"):
            with Image.open(bernard / "parts" / f"{orientation}_idle.png") as image:
                alpha = image.getchannel("A")
                left, top, right, bottom = alpha.point(lambda a: 255 if a >= 128 else 0).getbbox()
                # The profile at rest is about 464 room pixels high, at scale 0.32.
                check(image.mode == "RGBA" and alpha.getextrema()[0] == 0
                      and abs((bottom - top) * 0.32 - 464) <= 1
                      and abs((left + right) / 2 - 182) <= 2 and abs(bottom - 1454) <= 1,
                      f"Bernard {orientation}: transparent silhouette, height and ground pivot")
                # The rig's belt is ~656 px above the soles. Sample the brown leather
                # between the left suspender and buckle, flanked by shirt and trousers.
                shirt, belt, trousers = [image.getpixel((155, bottom - offset)) for offset in (694, 656, 630)]
                check(min(shirt[:3]) > 128 and belt[0] > belt[2] and trousers[2] > trousers[0]
                      and all(pixel[3] >= 128 for pixel in (shirt, belt, trousers)),
                      f"Bernard {orientation}: belt aligned with the side rig")

        invalid_profile(workspace, "Fred missing coat variant", lambda p: p["crops"].pop("torso_reverse"),
                        "prepare_parts.py", "Part names: missing=['torso_reverse']", name="dr_fred")
        invalid_profile(workspace, "Fred coat canvas", lambda p: p["crops"]["torso_reverse"].__setitem__(2, 800),
                        "prepare_parts.py", "Both torsos must share the same UV canvas", name="dr_fred")
        invalid_profile(workspace, "Fred rigid coat", lambda p: p.update(skirt=False),
                        "build.mjs", "longCoat requires skirt", name="dr_fred")

        path = workspace / SPRITES / "dave/dave.tscn"
        original = path.read_bytes()
        path.write_bytes(original + b"\n; verification divergence\n")
        changed = snapshot(workspace, "dave", include_mtime=True)
        run(workspace, "build.mjs", "dave", "--verify", failure="differs or is missing")
        check(snapshot(workspace, "dave", include_mtime=True) == changed, "Divergent scene diagnosed without overwriting it")
        path.write_bytes(original.replace(b"length = 0.96\n", b"length = 0\n", 1))
        changed = snapshot(workspace, "dave", include_mtime=True)
        run(workspace, "check.py", "dave", "--metadata-only", failure="Scene clip 'walk' has an invalid")
        check(snapshot(workspace, "dave", include_mtime=True) == changed, "Invalid scene duration diagnosed without Godot or writes")
        path.write_bytes(original)

        path = workspace / SPRITES / "dave/parts/head.png"
        with Image.open(path) as saved:
            image = saved.copy()
        r, g, b, a = image.getpixel((0, 0))
        image.putpixel((0, 0), (r ^ 1, g, b, a))
        image.save(path)
        changed = snapshot(workspace, "dave", include_mtime=True)
        run(workspace, "prepare_parts.py", "dave", "--verify", failure="Prepared part head.png differs")
        check(snapshot(workspace, "dave", include_mtime=True) == changed, "Changed pixel diagnosed without overwriting the PNG")

    print(f"SpritePipeline: OK ({len(PROFILES)} biped profiles, {len(TENTACLES)} tentacle profiles)")


if __name__ == "__main__":
    main()
