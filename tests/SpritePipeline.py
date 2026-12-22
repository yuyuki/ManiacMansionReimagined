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
PROFILES = ("bernard", "dave", "jeff", "razor", "dr_fred", "nurse_edna", "weird_ed", "syd", "wendy", "sandy")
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
    files = [folder / f"{name}.tscn", folder / "demo.tscn", *sorted((folder / "parts").glob("*.png"))]
    return {path.relative_to(folder): (hashlib.sha256(path.read_bytes()).digest(), path.stat().st_mtime_ns if include_mtime else None)
            for path in files}


def check(condition, message):
    if not condition:
        raise AssertionError(message)
    print(f"OK: {message}")


def verify(workspace, name):
    run(workspace, "prepare_parts.py", name, "--verify")
    run(workspace, "build.mjs", name, "--verify")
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


def main():
    with tempfile.TemporaryDirectory(prefix="maniac-sprite-pipeline-") as temp:
        workspace = Path(temp)
        (workspace / TOOLS / "profiles").mkdir(parents=True)
        for tool in ("prepare_parts.py", "build.mjs", "check.py"):
            shutil.copy2(ROOT / TOOLS / tool, workspace / TOOLS / tool)
        for name in PROFILES:
            shutil.copy2(ROOT / TOOLS / "profiles" / f"{name}.json", workspace / TOOLS / "profiles" / f"{name}.json")
            shutil.copytree(ROOT / SPRITES / "references" / f"{name}_sources",
                            workspace / SPRITES / "references" / f"{name}_sources")
            shutil.copytree(ROOT / SPRITES / name, workspace / SPRITES / name)
            before = snapshot(workspace, name, include_mtime=True)
            verify(workspace, name)
            check(snapshot(workspace, name, include_mtime=True) == before, f"{name} delivered derivatives reproducible without writes")
            generate(workspace, name)
            first = snapshot(workspace, name)
            verify(workspace, name)
            generate(workspace, name)
            check(snapshot(workspace, name) == first, f"{name} repeated regeneration identical")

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

    print(f"SpritePipeline: OK ({len(PROFILES)} profiles)")


if __name__ == "__main__":
    main()
