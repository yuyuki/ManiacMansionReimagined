"""Prepare the isolated RGBA textures described by a sprite profile."""
from pathlib import Path
import argparse
import json
import math
import re
from PIL import Image, ImageOps

TOOLS = Path(__file__).resolve().parent
SPRITES = TOOLS.parents[1] / "game/assets/sprites"


def visible_bounds(image):
    bounds = image.getchannel("A").point(lambda a: 255 if a >= 128 else 0).getbbox()
    if not bounds:
        raise ValueError("No opaque area to align")
    return bounds


def crop_box(box, image, key):
    if not isinstance(box, (list, tuple)) or len(box) != 4 or any(type(v) is not int for v in box):
        raise ValueError(f"Invalid crop: {key}")
    x, y, right, bottom = box
    if not (0 <= x < right <= image.width and 0 <= y < bottom <= image.height):
        raise ValueError(f"Invalid crop: {key}")
    return box


def prepare(name, verify=False):
    if not re.fullmatch("[a-z][a-z0-9_]*", name):
        raise ValueError("Invalid character id")
    config = json.loads((TOOLS / "profiles" / f"{name}.json").read_text(encoding="utf-8"))
    source = SPRITES / "references" / f"{name}_sources"
    output = SPRITES / name / "parts"
    required = {"head", "torso", "leg", "leg_left", "arm_left", "arm_right", "shoe", "shoe_left"}
    if config.get("integratedFeet"):
        required -= {"shoe", "shoe_left"}
    if config.get("oppositeHead"):
        required.add("head_reverse")
    if config.get("oppositeTorso"):
        required.add("torso_reverse")
    if config.get("oppositeLeg"):
        required.add("leg_reverse")
    crops, variants = config["crops"], config["variants"]
    declared = set(crops) | set(variants)
    duplicates = set(crops) & set(variants)
    if duplicates or declared != required:
        raise ValueError(f"Part names: missing={sorted(required - declared)}, unexpected={sorted(declared - required)}, duplicate={sorted(duplicates)}")
    parts = {}
    with Image.open(source / "parts.png") as atlas:
        if atlas.mode != "RGBA" or list(atlas.size) != config["atlas"]:
            raise ValueError(f"Unexpected atlas {atlas.size} {atlas.mode}")
        for key, box in crops.items():
            parts[key] = atlas.crop(crop_box(box, atlas, key))

    for key, spec in variants.items():
        if ("file" in spec) == ("from" in spec):
            raise ValueError(f"Variant {key} requires exactly one file or from")
        for dependency in ("from", "fitTo"):
            if dependency in spec and spec[dependency] not in parts:
                raise ValueError(f"Variant {key}: unknown or forward {dependency} dependency {spec[dependency]}")
        if "fitTo" in spec and "file" not in spec:
            raise ValueError(f"Variant {key}: fitTo requires file")
        if "file" in spec:
            raw = (source / spec["file"]).resolve()
            if raw.parent != source.resolve():
                raise ValueError("Variant must be inside the character source directory")
            with Image.open(raw) as image:
                part = image.convert("RGBA")
                if "fitTo" in spec:
                    # Isolated low-alpha pixels can span the whole generated canvas.
                    target = parts[spec["fitTo"]]
                    left, top, right, bottom = visible_bounds(target)
                    part = part.crop(visible_bounds(part))
                    part = part.resize((right-left, bottom-top), Image.Resampling.LANCZOS)
                    aligned = Image.new("RGBA", target.size)
                    aligned.paste(part, (left, top))
                    part = aligned
                else:
                    box = spec.get("box") if "box" in spec else part.getchannel("A").getbbox()
                    part = part.crop(crop_box(box, part, key))
                    size = spec.get("size")
                    if not isinstance(size, list) or len(size) != 2 or any(type(v) is not int or v <= 0 for v in size):
                        raise ValueError(f"Variant {key}: invalid size")
                    part = part.resize(tuple(spec["size"]), Image.Resampling.LANCZOS)
        else:
            part = parts[spec["from"]].copy()
        if spec.get("mirror"):
            part = ImageOps.mirror(part)
        if "shade" in spec:
            if not isinstance(spec["shade"], list) or len(spec["shade"]) != 2 or any(
                type(v) not in (int, float) or not math.isfinite(v) or v < 0 for v in spec["shade"]
            ):
                raise ValueError(f"Variant {key}: invalid shade")
            start, end = spec["shade"]
            pixels = part.load()
            for x in range(part.width):
                factor = start + round(end - start, 8) * (x / max(1, part.width - 1))
                for y in range(part.height):
                    r, g, b, a = pixels[x, y]
                    if a:
                        pixels[x, y] = (round(r * factor), round(g * factor), round(b * factor), a)
        parts[key] = part

    if config.get("oppositeTorso"):
        if parts["torso_reverse"].size != parts["torso"].size:
            raise ValueError("Both torsos must share the same UV canvas")
    if config.get("oppositeHead"):
        if parts["head_reverse"].size != parts["head"].size:
            raise ValueError("Both heads must share the same canvas")
    if config.get("oppositeLeg"):
        if parts["leg_reverse"].size != parts["leg"].size:
            raise ValueError("Both outer legs must share the same UV canvas")
    for key, metrics in (("leg", config["leg"]), ("leg_left", config["leg"]),
                         ("arm_right", config["arms"]["R"]), ("arm_left", config["arms"]["L"])):
        if parts[key].size != tuple(metrics[:2]):
            raise ValueError(f"Mesh and texture sizes differ for {key}")
    for key, part in parts.items():
        if not part.getchannel("A").getbbox():
            raise ValueError(f"Empty part: {key}")
    if verify:
        existing = {path.stem for path in output.glob("*.png")}
        if existing != required:
            raise ValueError(f"Prepared part names differ: {sorted(existing ^ required)}")
        for key, part in parts.items():
            with Image.open(output / f"{key}.png") as saved:
                if saved.mode != "RGBA" or saved.size != part.size or saved.tobytes() != part.tobytes():
                    raise ValueError(f"Prepared part {key}.png differs from reconstruction")
        print(f"OK: {name} {len(parts)} reproducible RGBA parts")
        return
    output.mkdir(parents=True, exist_ok=True)
    for key, part in parts.items():
        part.save(output / f"{key}.png")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("id", type=str.lower)
    parser.add_argument("--verify", action="store_true", help="Compare reconstructed pixels without writing files")
    args = parser.parse_args()
    try:
        prepare(args.id, args.verify)
    except (OSError, ValueError, KeyError, TypeError) as error:
        parser.exit(1, f"{args.id}: {error}\n")
