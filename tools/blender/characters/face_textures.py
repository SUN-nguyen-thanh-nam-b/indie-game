"""Skin, eye, brow and lash maps from MPFB's CC0 pictures. The skin map keeps only the head and hands.

blender -b -P tools/blender/characters/face_textures.py
"""
import math
import os
import sys

import bmesh
import bpy
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import mpfb_api  # noqa: E402
from character_builds import BUILDS, FACES  # noqa: E402
from skin_paint import paint, shade_mouth  # noqa: E402

OUT = os.path.abspath(os.path.join(os.path.dirname(__file__), "../../../Assets/Game/Art/Textures/characters"))
SIZE = 1024
HAIR_MEAN = 0.5
SPILL = 6
# MPFB's skin layout -> ours: (left, bottom, right, top) there, scale, (left, bottom) here
HEAD, NAPE = (0.639, 0.147, 0.996, 0.820), (0.255, 0.877, 0.506, 0.976)
RIGHT_HAND, LEFT_HAND = (0.359, 0.010, 0.556, 0.199), (0.568, 0.009, 0.765, 0.198)
LAYOUT = (
    (HEAD, 1.45, (0.006, 0.010)),
    (NAPE, 1.45, (0.540, 0.840)),
    (RIGHT_HAND, 1.15, (0.540, 0.010)),
    (LEFT_HAND, 1.15, (0.770, 0.010)),
)
HANDS_MIRROR = 1.537  # the hands' pieces mirror each other: u of one + u of the other
# plain patches of the map for the inside of the mouth: their middles, half size, colours
MOUTH, TEETH, PATCH = (0.65, 0.45), (0.8, 0.45), 0.05
UPPER_LASHES = 0.4  # MPFB's lower ones are as thick as the upper ones, which looks painted on
# where the irises lie on MPFB's eye pictures; per colour, how much of its own hue stays and a tint
IRISES, IRIS, IRIS_EDGE = ((0.296, 0.296), (0.708, 0.704)), 0.122, 0.02
IRIS_LOOKS = {"grey": (0.4, (0.56, 0.57, 0.56)), "lightblue": (0.05, (0.60, 0.67, 0.72)), "brownlight": (0.45, (0.92, 0.70, 0.48))}
MOUTH_COLOR, TEETH_COLOR = (0.16, 0.045, 0.04), (0.66, 0.6, 0.53)


def move_uv(u, v):
    """Our place for a point of MPFB's skin layout, or None for skin that never shows."""
    for (left, bottom, right, top), scale, (x, y) in LAYOUT:
        if left <= u <= right and bottom <= v <= top:
            return x + (u - left) * scale, y + (v - bottom) * scale
    return None


def nearest_uv(u, v):
    """The painted spot of MPFB's skin layout next to this one."""
    spots = [(min(max(u, left), right), min(max(v, bottom), top)) for (left, bottom, right, top), _, _ in LAYOUT]
    return min(spots, key=lambda spot: math.dist(spot, (u, v)))


def load(path):
    image = bpy.data.images.load(path)
    image.colorspace_settings.name = "Non-Color"
    image.alpha_mode = "CHANNEL_PACKED"
    width, height = image.size
    pixels = np.empty(width * height * 4, dtype=np.float32)
    image.pixels.foreach_get(pixels)
    bpy.data.images.remove(image)
    return pixels.reshape(height, width, 4)


def save(name, pixels):
    height, width = pixels.shape[:2]
    image = bpy.data.images.new(name, width, height, alpha=True)
    image.colorspace_settings.name = "Non-Color"
    image.alpha_mode = "CHANNEL_PACKED"
    image.pixels.foreach_set(np.clip(pixels, 0, 1).astype(np.float32).ravel())
    image.file_format = "PNG"
    image.filepath_raw = os.path.join(OUT, name + "_Color.png")
    image.save()
    bpy.data.images.remove(image)
    print("wrote", name)


def shrink(pixels, size):
    step = pixels.shape[0] // size
    if step <= 1:
        return pixels
    return pixels.reshape(size, step, pixels.shape[1] // step, step, 4).mean(axis=(1, 3))


def sample(pixels, u, v):
    height, width = pixels.shape[:2]
    x, y = np.clip(u * width - 0.5, 0, width - 1.001), np.clip(v * height - 0.5, 0, height - 1.001)
    x0, y0 = x.astype(int), y.astype(int)
    fx, fy = (x - x0)[..., None], (y - y0)[..., None]
    low = pixels[y0, x0] * (1 - fx) + pixels[y0, x0 + 1] * fx
    high = pixels[y0 + 1, x0] * (1 - fx) + pixels[y0 + 1, x0 + 1] * fx
    return low * (1 - fy) + high * fy


def picture_of_skin(name):
    folder = mpfb_api.asset("skins", name)
    return load(next(os.path.join(folder, f) for f in sorted(os.listdir(folder)) if f.endswith(".png")))


def seen_skin():
    """True where the game's heads and hands show the map, and a little round it. The rest of MPFB's pictures stays out of the repo."""
    from build_body import visible_skin
    seen = np.zeros((SIZE, SIZE), dtype=bool)
    v, u = np.mgrid[0:SIZE, 0:SIZE].astype(np.float32) + 0.5
    for build in BUILDS:
        head, hands = visible_skin(mpfb_api.Person(build))
        bmesh.ops.delete(hands, geom=[face for face in hands.faces if face.calc_center_median().x > 0], context="FACES")
        for edit in (head, hands):
            layer = edit.loops.layers.uv.active
            for a, b, c in ([loop[layer].uv * SIZE for loop in loops] for loops in edit.calc_loop_triangles()):
                box = tuple(slice(max(0, int(min(q[i] for q in (a, b, c))) - SPILL), int(max(q[i] for q in (a, b, c))) + SPILL + 1) for i in (1, 0))
                x, y = u[box], v[box]
                turn = 1 if (b - a).cross(c - a) > 0 else -1
                inside = np.ones(x.shape, dtype=bool)
                for p, q in ((a, b), (b, c), (c, a)):
                    edge = (q - p) * turn
                    inside &= edge.x * (y - p.y) - edge.y * (x - p.x) >= -SPILL * edge.length
                seen[box] |= inside
    right = seen[:, int(LAYOUT[2][2][0] * SIZE):int(LAYOUT[3][2][0] * SIZE)] & (v[:, :1] < 0.25 * SIZE)
    rows, columns = np.nonzero(right)
    seen[rows, np.minimum(int(HANDS_MIRROR * SIZE) - 1 - int(LAYOUT[2][2][0] * SIZE) - columns, SIZE - 1)] = True
    return seen


def skin(character, seen):
    source, look = picture_of_skin(FACES[character]["skin"]), FACES[character].get("paint")
    if look:
        source = paint(source, look, FACES[character]["hairline"], picture_of_skin(look["older"][0]) if "older" in look else None)
    source = shade_mouth(source)
    made = np.empty((SIZE, SIZE, 4), dtype=np.float32)
    left, bottom, right, top = HEAD
    made[:] = source[int((bottom + 0.35 * (top - bottom)) * source.shape[0]), int((left + right) / 2 * source.shape[1])]
    if look:
        left, bottom, right, top = (int(edge * source.shape[0]) for edge in NAPE)
        made[:] = plain = np.median(source[bottom:top, left:right].reshape(-1, 4), axis=0)
    v, u = (np.mgrid[0:SIZE, 0:SIZE] + 0.5) / SIZE
    for (left, bottom, right, top), scale, (x, y) in LAYOUT:
        inside = (u >= x) & (u <= x + (right - left) * scale) & (v >= y) & (v <= y + (top - bottom) * scale)
        made[inside] = sample(source, left + (u[inside] - x) / scale, bottom + (v[inside] - y) / scale)
    for (x, y), colour in ((MOUTH, MOUTH_COLOR), (TEETH, TEETH_COLOR)):
        made[(abs(u - x) < PATCH) & (abs(v - y) < PATCH), :3] = colour
    if look:
        made[~seen] = plain
    made[..., 3] = 1
    save("skin_" + character, made)


def tintable(name, path, above=0):
    """Grey strands with their cut-out alpha; the colour comes from the material. Nothing below `above` is kept."""
    pixels = shrink(load(path), SIZE)
    pixels[:int(above * pixels.shape[0]), :, 3] = 0
    grey = pixels[..., :3].mean(axis=2)
    solid = pixels[..., 3] > 0.5
    light = np.sqrt(np.clip(grey, 0, 1))
    grey = HAIR_MEAN * (0.35 + 0.65 * light / light[solid].mean())
    grey[~solid] = np.where(pixels[..., 3][~solid] > 0.05, grey[~solid], HAIR_MEAN * 0.8)
    save(name, np.dstack([grey, grey, grey, pixels[..., 3]]))


def calm(pixels, eyes):
    """MPFB's eyes glow like coloured glass; people's are darker and nearly grey."""
    colour = pixels[..., :3]
    grey = colour.mean(axis=2, keepdims=True)
    if eyes == "brown":
        share = np.clip((colour.max(axis=2, keepdims=True) - colour.min(axis=2, keepdims=True)) / 0.3, 0, 1)
        own, tint = 0, (1.15, 0.8, 0.58)
    else:
        v, u = (np.mgrid[0:pixels.shape[0], 0:pixels.shape[1]] + 0.5) / pixels.shape[0]
        away = np.minimum(*(np.hypot(u - x, v - y) for x, y in IRISES))[..., None]
        share = np.clip((IRIS - away) / IRIS_EDGE, 0, 1)
        own, tint = IRIS_LOOKS[eyes]
    pixels[..., :3] = colour * (1 - share) + (colour * own + grey * (1 - own)) * np.array(tint) * share
    return pixels


def picture(folder):
    return next(os.path.join(folder, f) for f in sorted(os.listdir(folder)) if f.endswith("_diffuse.png") or f == os.path.basename(folder) + ".png")


if __name__ == "__main__":
    mpfb_api.enable()
    seen = seen_skin()
    for character in FACES:
        skin(character, seen)
    for brows in sorted({face["brows"] for face in FACES.values()}):
        tintable(brows, picture(mpfb_api.asset("eyebrows", brows)))
    tintable("eyelashes01", picture(mpfb_api.asset("eyelashes", "eyelashes01")), UPPER_LASHES)
    for eyes in sorted({face["eyes"] for face in FACES.values()}):
        save("eye_" + eyes, calm(shrink(load(mpfb_api.asset("eyes", "materials", eyes + "_eye.png")), 512), eyes))
