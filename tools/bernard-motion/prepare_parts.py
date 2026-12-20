"""Prepare rigid Bernard cutout textures from bernard_sources/parts.png.

Run from the repository root:
    python tools/bernard-motion/prepare_parts.py

Source atlas is read-only. Right-side crops match the V4 reference. The
separate, authored left-arm and left-shoe raw images are preserved while this
script creates trimmed, size-matched derivatives and a shaded left leg.
"""
from pathlib import Path
from PIL import Image, ImageOps

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "game/assets/sprites/bernard/parts"
OUT.mkdir(parents=True, exist_ok=True)
SOURCE = ROOT / "game/assets/sprites/references/bernard_sources"
ATLAS = SOURCE / "parts.png"

# [left, top, right, bottom), verified against the source renderer.
PARTS = {
    "head": (82, 101, 500, 583),
    "torso": (600, 120, 840, 640),
    "arm_right": (1040, 115, 1210, 657),
    "leg": (1440, 73, 1630, 677),
    "shoe": (1807, 334, 2093, 460),
}

with Image.open(ATLAS) as atlas:
    if atlas.mode != "RGBA" or atlas.size[0] != 2172:
        raise ValueError(f"Unexpected atlas {atlas.size} {atlas.mode}")
    for name, box in PARTS.items():
        part = atlas.crop(box)
        if part.getchannel("A").getbbox() is None:
            raise ValueError(f"Empty crop: {name}")
        part.save(OUT / f"{name}.png")

def visible_crop(path: Path) -> Image.Image:
    with Image.open(path) as raw:
        raw = raw.convert("RGBA")
        alpha_box = raw.getchannel("A").getbbox()
        if alpha_box is None:
            raise ValueError(f"Generated image has no visible pixels: {path.name}")
        return raw.crop(alpha_box)


# Author a distinct left arm with the palm visible. The final walking-facing
# orientation is a mirror of this authored hand, never of the right arm.
arm_left = visible_crop(SOURCE / "arm_left_palm_raw.png")
arm_left_width = round(arm_left.width * 542 / arm_left.height)
arm_left_palm = arm_left.resize((arm_left_width, 542), Image.Resampling.LANCZOS)

ImageOps.mirror(arm_left_palm).save(OUT / "arm_left.png")

# Distinct inner-side shoe, generated from the atlas reference, not mirrored.
shoe_left = visible_crop(SOURCE / "shoe_left_raw.png")
shoe_left_height = round(shoe_left.height * 286 / shoe_left.width)
shoe_left.resize((286, shoe_left_height), Image.Resampling.LANCZOS).save(
    OUT / "shoe_left.png")

# Slightly darken the left trouser leg, with a gentle shadow gradient from right.
with Image.open(OUT / "leg.png") as source_leg:
    leg = source_leg.convert("RGBA")
    pixels = leg.load()
    width, height = leg.size
    for x in range(width):
        factor = 0.96 - 0.08 * (x / max(1, width - 1))
        for y in range(height):
            r, g, b, a = pixels[x, y]
            if a:
                pixels[x, y] = (round(r * factor), round(g * factor),
                                round(b * factor), a)
    leg.save(OUT / "leg_left.png")

print("Prepared cutout PNGs, a palm-facing mirrored left arm, shaded left leg, and distinct left shoe.")
