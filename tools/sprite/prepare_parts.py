"""Prepare the isolated RGBA textures described by a sprite profile."""
from pathlib import Path
import argparse
import json
import math
import re
from statistics import median
from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageOps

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


def fit_vertical(image, size, rows, key):
    """Map landmarks in the cropped source to the same heights as the resting rig."""
    if not isinstance(rows, list) or not rows:
        raise ValueError(f"Variant {key}: invalid verticalFit")
    result = Image.new("RGBA", size)
    source = target = 0
    for pair in [*rows, [image.height, size[1]]]:
        if (not isinstance(pair, list) or len(pair) != 2 or any(type(y) is not int for y in pair)
                or not source < pair[0] <= image.height or not target < pair[1] <= size[1]):
            raise ValueError(f"Variant {key}: invalid verticalFit")
        # Sample the original crop across row boundaries, avoiding seams and a second resize.
        band = image.resize((size[0], pair[1] - target), Image.Resampling.LANCZOS,
                            box=(0, source, image.width, pair[0]))
        result.paste(band, (0, target))
        source, target = pair
    return result


def isolate_sheet(image, box, holes, shadow_from, key, hair_until=None):
    """Cut a single pose from the retained ivory-background turnaround sheet."""
    crop = image.convert("RGB").crop(crop_box(box, image, key))
    width, height = crop.size
    if type(shadow_from) is not int or not box[1] < shadow_from < box[3]:
        raise ValueError(f"Variant {key}: invalid shadow row")
    if not isinstance(holes, list):
        raise ValueError(f"Variant {key}: invalid background holes")
    margin = [crop.getpixel((x, y)) for x in (0, width - 1) for y in range(0, height, 20)]
    background = tuple(round(median(rgb[i] for rgb in margin)) for i in range(3))
    difference = ImageChops.difference(crop, Image.new("RGB", crop.size, background))
    red, green, blue = difference.split()
    distance = ImageChops.lighter(ImageChops.lighter(red, green), blue)
    # Follow the ink, not the paper texture. Closing the mask would bridge
    # fingers, curls and trouser legs, trapping opaque paper inside the pose.
    mask = distance.point(lambda value: 255 if value >= 68 else 0)
    # Fine, pale ink around white hair needs a lower barrier. Restrict it
    # to the indicated head region so the hands and feet stay separated.
    if hair_until is not None:
        if type(hair_until) is not int or not box[1] < hair_until < shadow_from:
            raise ValueError(f"Variant {key}: invalid pale hair row")
        hair_box = (0, 0, width, hair_until - box[1])
        hair = distance.crop(hair_box)
        ink = hair.point(lambda value: 255 if value >= 23 else 0)
        mask.paste(ink.filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.MinFilter(3)), (0, 0))
    # The reference's cast shadow is shallower than the dark outline of the sole.
    row = shadow_from - box[1]
    lower = distance.crop((0, row, width, height)).point(lambda value: 255 if value >= 115 else 0)
    mask.paste(lower, (0, row))
    if mask.getpixel((0, 0)) != 0:
        raise ValueError(f"Variant {key}: crop needs a background margin")
    ImageDraw.floodfill(mask, (0, 0), 128)
    # Retain white fabric and highlights inside the dark outline. Mark actual
    # enclosed background gaps manually (e.g. between arms and torso).
    for point in holes:
        if (not isinstance(point, list) or len(point) != 2 or any(type(v) is not int for v in point)
                or not box[0] <= point[0] < box[2] or not box[1] <= point[1] < box[3]):
            raise ValueError(f"Variant {key}: invalid background hole")
        local = (point[0] - box[0], point[1] - box[1])
        if mask.getpixel(local) == 255:
            raise ValueError(f"Variant {key}: background hole intersects artwork")
        ImageDraw.floodfill(mask, local, 128)
    mask = mask.point(lambda value: 0 if value == 128 else 255)
    if hair_until:
        # Release paper caught by the temporary seal at a curl's tip without
        # crossing the original ink, even where a strand is a single pixel.
        sealed = mask.crop(hair_box)
        for _ in range(2):
            sealed = ImageChops.lighter(ink, sealed.filter(ImageFilter.MinFilter(3)))
        mask.paste(sealed, (0, 0))
    # Keep the pose crossing the centre row, excluding nearby poses at crop edges.
    middle = height // 2
    candidates = [x for x in range(width) if mask.getpixel((x, middle)) == 255]
    if not candidates:
        raise ValueError(f"Variant {key}: no central silhouette")
    seed = min(candidates, key=lambda x: abs(x - width / 2))
    ImageDraw.floodfill(mask, (seed, middle), 128)
    mask = mask.point(lambda value: 255 if value == 128 else 0)
    bounds = mask.getbbox()
    if not bounds or min(bounds[:2]) == 0 or bounds[2] == width or bounds[3] == height:
        raise ValueError(f"Variant {key}: clipped silhouette")
    # Recover the foreground colour of partially covered edge pixels. The
    # source is flattened against ivory, so retaining its RGB unchanged would
    # leave a pale fringe on dark rooms. The interior retains its original RGB.
    interior = mask.filter(ImageFilter.MinFilter(3))
    border = mask.filter(ImageFilter.MaxFilter(3))
    rgba = crop.convert("RGBA")
    rgba.putalpha(interior)
    pixels, edge, contrast = rgba.load(), ImageChops.subtract(border, interior).load(), distance.load()
    for y in range(bounds[1] - 1, bounds[3] + 1):
        for x in range(bounds[0] - 1, bounds[2] + 1):
            if not edge[x, y]:
                continue
            rgb = pixels[x, y][:3]
            # The outline is dark on all sheets. A bright speck above the
            # paper colour must never count as a fully opaque ink pixel.
            threshold = 95 if y >= row else 16
            ink_level = 145 if hair_until and y < hair_until - box[1] else 228
            alpha = min(1.0, (contrast[x, y] - threshold) / (ink_level - threshold))
            if alpha <= 0:
                continue
            foreground = tuple(max(0, min(255, round(bg + (value - bg) / alpha)))
                               for value, bg in zip(rgb, background))
            pixels[x, y] = (*foreground, round(255 * alpha))
    visible = visible_bounds(rgba)
    # The target canvas adds transparent padding after resampling.
    return rgba.crop(visible), visible[1] + box[1]


def sheet_variant(image, spec, key):
    part, source_top = isolate_sheet(image, spec["box"], spec.get("holes", []), spec["shadowFrom"], key,
                                     spec.get("paleHairUntil"))
    size = spec.get("size")
    if not isinstance(size, list) or len(size) != 2 or any(type(v) is not int or v <= 8 for v in size):
        raise ValueError(f"Variant {key}: invalid size")
    # Four transparent pixels on every side protect the sampled outline.
    inner_size = (size[0] - 8, size[1] - 8)
    landmarks = spec.get("landmarks", [])
    if (not isinstance(landmarks, list) or any(not isinstance(pair, list) or len(pair) != 2
            or any(type(v) is not int for v in pair) for pair in landmarks)):
        raise ValueError(f"Variant {key}: invalid landmarks")
    if landmarks:
        rows = [[source_y - source_top, target_y] for source_y, target_y in landmarks]
        part = fit_vertical(part, inner_size, rows, key)
    else:
        part = part.resize(inner_size, Image.Resampling.LANCZOS)
    result = Image.new("RGBA", tuple(size))
    result.paste(part, (4, 4))
    return result


def support_bounds(image, bounds):
    # The visible shoes or tentacle base determine the horizontal anchor, not
    # the head, hair or curled tip. Use the bottom five percent of the pose.
    left, top, right, bottom = bounds
    band = max(1, round((bottom - top) * 0.05))
    support = image.getchannel("A").crop((0, bottom - band, image.width, bottom))
    return support.point(lambda value: 255 if value >= 128 else 0).getbbox()


def close_eyelids(image, eyes, key):
    """Draw the closed eyelid over the eye opening, preserving the glasses and alpha."""
    if not isinstance(eyes, list) or not eyes:
        raise ValueError(f"Variant {key}: invalid eyelids")
    result = image.copy()
    for eye in eyes:
        outline, crease, skin = (eye.get(field) for field in ("outline", "crease", "skin"))
        for points, count in ((outline, None), (crease, 3)):
            if (not isinstance(points, list) or len(points) < 3 or
                    (count is not None and len(points) != count) or
                    any(not isinstance(p, list) or len(p) != 2 or any(type(v) is not int for v in p)
                        or not (0 <= p[0] < image.width and 0 <= p[1] < image.height) for p in points)):
                raise ValueError(f"Variant {key}: invalid eyelid coordinates")
        if (not isinstance(skin, list) or len(skin) != 2 or
                any(not isinstance(rgb, list) or len(rgb) != 3 or
                    any(type(v) is not int or not 0 <= v <= 255 for v in rgb) for rgb in skin)):
            raise ValueError(f"Variant {key}: invalid eyelid colors")
        feather = eye.get("feather", 0)
        if type(feather) is not int or not 0 <= feather <= 4:
            raise ValueError(f"Variant {key}: invalid eyelid feather")
        x0, y0 = (min(p[i] for p in outline) - 2 - feather for i in (0, 1))
        x1, y1 = (max(p[i] for p in outline) + 3 + feather for i in (0, 1))
        if not (0 <= x0 < x1 <= image.width and 0 <= y0 < y1 <= image.height):
            raise ValueError(f"Variant {key}: invalid eyelid bounds")
        scale = 4
        size = ((x1-x0)*scale, (y1-y0)*scale)
        mask = Image.new("L", size)
        local = lambda p: ((p[0]-x0)*scale, (p[1]-y0)*scale)
        ImageDraw.Draw(mask).polygon([local(p) for p in outline], fill=255)
        if feather:
            mask = mask.filter(ImageFilter.GaussianBlur(feather * scale / 2))
        paint = Image.new("RGB", size)
        draw = ImageDraw.Draw(paint)
        for y in range(size[1]):
            t = y / (size[1] - 1)
            color = tuple(round(a+(b-a)*t) for a, b in zip(*skin))
            draw.line((0, y, size[0], y), fill=color)
        # A quadratic arc describes the closed lash line inside the painted lid.
        a, b, c = map(local, crease)
        arc = []
        for i in range(33):
            t = i / 32
            arc.append(tuple(round((1-t)**2*a[j]+2*t*(1-t)*b[j]+t*t*c[j]) for j in (0, 1)))
        draw.line(arc, fill=(68, 34, 29), width=3*scale, joint="curve")
        patch_size = (x1-x0, y1-y0)
        base = result.crop((x0, y0, x1, y1))
        patch = Image.composite(paint.resize(patch_size, Image.Resampling.LANCZOS),
                                base.convert("RGB"), mask.resize(patch_size, Image.Resampling.LANCZOS))
        patch.putalpha(base.getchannel("A"))
        result.paste(patch, (x0, y0))
    return result


def prepare(name, verify=False):
    if not re.fullmatch("[a-z][a-z0-9_]*", name):
        raise ValueError("Invalid character id")
    config = json.loads((TOOLS / "profiles" / f"{name}.json").read_text(encoding="utf-8"))
    source = SPRITES / "references" / f"{name}_sources"
    output = SPRITES / name / "parts"
    tentacle = config.get("morphology") == "tentacle"
    if "morphology" in config and not tentacle:
        raise ValueError("Invalid morphology")
    required = set() if tentacle else {"head", "torso", "leg", "leg_left", "arm_left", "arm_right", "shoe", "shoe_left"}
    if config.get("integratedFeet"):
        required -= {"shoe", "shoe_left"}
    if config.get("oppositeHead"):
        required.add("head_reverse")
    if config.get("oppositeTorso"):
        required.add("torso_reverse")
    if config.get("oppositeLeg"):
        required.add("leg_reverse")
    views = config.get("orientationViews", {})
    directions = {"front", "back", "right"} if tentacle else {"front", "back"}
    if tentacle and ("orientationViews" not in config or "idleExpressions" in config):
        raise ValueError("Tentacle requires orientation views without eyelids")
    if "idleExpressions" in config:
        if "orientationViews" not in config:
            raise ValueError("Idle expressions require orientation views")
        expression = config["idleExpressions"]
        if not isinstance(expression, dict) or type(expression.get("opaqueGlasses", False)) is not bool:
            raise ValueError("Invalid idle expressions")
        if expression.get("opaqueGlasses") and ("blinkStart" in expression or "blinkDuration" in expression):
            raise ValueError("Blink timing incompatible with opaque glasses")
        if not expression.get("opaqueGlasses"):
            required.update(("front_blink", "head_blink"))
            if config.get("oppositeHead"):
                required.add("head_reverse_blink")
    if "orientationViews" in config:
        if not isinstance(views, dict) or set(views) != directions:
            raise ValueError("Orientation views require front, back and right" if tentacle else "Orientation views require front and back")
        for orientation, view in views.items():
            if not isinstance(view, dict) or view.get("part") != f"{orientation}_idle":
                raise ValueError(f"Invalid orientation part: {orientation}")
            required.add(view["part"])
    crops, variants = config["crops"], config["variants"]
    declared = set(crops) | set(variants)
    duplicates = set(crops) & set(variants)
    if duplicates or declared != required:
        raise ValueError(f"Part names: missing={sorted(required - declared)}, unexpected={sorted(declared - required)}, duplicate={sorted(duplicates)}")
    parts = {}
    if not tentacle:
        with Image.open(source / "parts.png") as atlas:
            if atlas.mode != "RGBA" or list(atlas.size) != config["atlas"]:
                raise ValueError(f"Unexpected atlas {atlas.size} {atlas.mode}")
            for key, box in crops.items():
                parts[key] = atlas.crop(crop_box(box, atlas, key))

    for key, spec in variants.items():
        if sum(field in spec for field in ("file", "from", "sheet")) != 1:
            raise ValueError(f"Variant {key} requires exactly one file, from or sheet")
        for dependency in ("from", "fitTo"):
            if dependency in spec and spec[dependency] not in parts:
                raise ValueError(f"Variant {key}: unknown or forward {dependency} dependency {spec[dependency]}")
        if "fitTo" in spec and "file" not in spec:
            raise ValueError(f"Variant {key}: fitTo requires file")
        if "verticalFit" in spec and ("file" not in spec or "fitTo" in spec):
            raise ValueError(f"Variant {key}: verticalFit requires a file and an explicit size")
        if "sheet" in spec:
            if (key not in {view["part"] for view in views.values()} or
                    not isinstance(spec["sheet"], str) or
                    not re.fullmatch(re.escape(name) + r"_turnaround_contact_v[1-9][0-9]*\.png", spec["sheet"])):
                raise ValueError(f"Variant {key}: invalid orientation sheet")
            if set(spec) - {"sheet", "box", "size", "holes", "shadowFrom", "landmarks", "paleHairUntil"}:
                raise ValueError(f"Variant {key}: unsupported orientation sheet field")
            with Image.open(SPRITES / "references" / spec["sheet"]) as image:
                part = sheet_variant(image, spec, key)
        elif "file" in spec:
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
                    if "verticalFit" in spec:
                        part = fit_vertical(part, size, spec["verticalFit"], key)
                    else:
                        part = part.resize(tuple(size), Image.Resampling.LANCZOS)
        else:
            part = parts[spec["from"]].copy()
        if "eyelids" in spec:
            source_part = {"head_blink": "head", "head_reverse_blink": "head_reverse", "front_blink": "front_idle"}.get(key)
            if not source_part or spec.get("from") != source_part:
                raise ValueError(f"Variant {key}: invalid eyelid source")
            part = close_eyelids(part, spec["eyelids"], key)
        elif key.endswith("_blink"):
            raise ValueError(f"Variant {key}: invalid eyelids")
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
    if not tentacle:
        for key, metrics in (("leg", config["leg"]), ("leg_left", config["leg"]),
                             ("arm_right", config["arms"]["R"]), ("arm_left", config["arms"]["L"])):
            if parts[key].size != tuple(metrics[:2]):
                raise ValueError(f"Mesh and texture sizes differ for {key}")
    for key, part in parts.items():
        if not part.getchannel("A").getbbox():
            raise ValueError(f"Empty part: {key}")
    for orientation, view in views.items():
        part = parts[view["part"]]
        bounds = visible_bounds(part)
        if "sheet" in variants.get(view["part"], {}):
            left, _, right, _ = support_bounds(part, bounds)
        else:
            left, _, right, _ = bounds
        ground = view.get("ground")
        if (not isinstance(ground, list) or len(ground) != 2 or
                any(type(v) is not int for v in ground) or
                abs(ground[0] - (left + right) / 2) > 2 or
                abs(ground[1] - bounds[3]) > 1):
            raise ValueError(f"Invalid ground anchor: {orientation}")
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
