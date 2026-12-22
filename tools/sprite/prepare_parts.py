"""Prepare the isolated RGBA textures described by a sprite profile."""
from pathlib import Path
import argparse
import json
import re
from PIL import Image, ImageOps

TOOLS = Path(__file__).resolve().parent
SPRITES = TOOLS.parents[1] / "game/assets/sprites"


def visible_bounds(image):
    bounds = image.getchannel("A").point(lambda a: 255 if a >= 128 else 0).getbbox()
    if not bounds:
        raise ValueError("No opaque area to align")
    return bounds


def prepare(name):
    if not re.fullmatch("[a-z][a-z0-9_]*", name):
        raise ValueError("Invalid character id")
    config = json.loads((TOOLS / "profiles" / f"{name}.json").read_text(encoding="utf-8"))
    source = SPRITES / "references" / f"{name}_sources"
    output = SPRITES / name / "parts"
    parts = {}
    with Image.open(source / "parts.png") as atlas:
        if atlas.mode != "RGBA" or list(atlas.size) != config["atlas"]:
            raise ValueError(f"Unexpected atlas {atlas.size} {atlas.mode}")
        for key, (x, y, right, bottom) in config["crops"].items():
            if not (0 <= x < right <= atlas.width and 0 <= y < bottom <= atlas.height):
                raise ValueError(f"Invalid crop: {key}")
            parts[key] = atlas.crop((x, y, right, bottom))

    for key, spec in config["variants"].items():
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
                    part = part.crop(spec.get("box") or part.getchannel("A").getbbox())
                    part = part.resize(tuple(spec["size"]), Image.Resampling.LANCZOS)
        else:
            part = parts[spec["from"]].copy()
        if spec.get("mirror"):
            part = ImageOps.mirror(part)
        if "shade" in spec:
            start, end = spec["shade"]
            pixels = part.load()
            for x in range(part.width):
                factor = start + round(end - start, 8) * (x / max(1, part.width - 1))
                for y in range(part.height):
                    r, g, b, a = pixels[x, y]
                    if a:
                        pixels[x, y] = (round(r * factor), round(g * factor), round(b * factor), a)
        parts[key] = part

    required = {"head", "torso", "leg", "leg_left", "arm_left", "arm_right", "shoe", "shoe_left"}
    if config.get("integratedFeet"):
        required -= {"shoe", "shoe_left"}
    if config.get("oppositeHead"):
        required.add("head_reverse")
        if parts["head_reverse"].size != parts["head"].size:
            raise ValueError("Both heads must share the same canvas")
    if config.get("oppositeLeg"):
        required.add("leg_reverse")
        if parts["leg_reverse"].size != parts["leg"].size:
            raise ValueError("Both outer legs must share the same UV canvas")
    if set(parts) != required:
        raise ValueError(f"Unexpected parts: {set(parts) ^ required}")
    for key, metrics in (("leg", config["leg"]), ("leg_left", config["leg"]),
                         ("arm_right", config["arms"]["R"]), ("arm_left", config["arms"]["L"])):
        if parts[key].size != tuple(metrics[:2]):
            raise ValueError(f"Mesh and texture sizes differ for {key}")
    for key, part in parts.items():
        if not part.getchannel("A").getbbox():
            raise ValueError(f"Empty part: {key}")
    output.mkdir(parents=True, exist_ok=True)
    for key, part in parts.items():
        part.save(output / f"{key}.png")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("id", type=str.lower)
    prepare(parser.parse_args().id)
