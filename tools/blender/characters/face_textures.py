"""Skin, eye, brow and hair maps from MPFB's CC0 pictures. The skin map keeps only the head and hands.

blender -b -P tools/blender/characters/face_textures.py
"""
import os
import sys

import bpy
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import mpfb_api  # noqa: E402
from character_builds import FACES, HAIR  # noqa: E402

OUT = os.path.abspath(os.path.join(os.path.dirname(__file__), "../../../Assets/Game/Art/Textures/characters"))
SIZE = 1024
HAIR_MEAN = 0.5
# MPFB's skin layout -> ours: (left, bottom, right, top) there, scale, (left, bottom) here
HEAD, NAPE = (0.639, 0.147, 0.996, 0.820), (0.255, 0.877, 0.506, 0.976)
RIGHT_HAND, LEFT_HAND = (0.359, 0.010, 0.556, 0.199), (0.568, 0.009, 0.765, 0.198)
LAYOUT = (
    (HEAD, 1.45, (0.006, 0.010)),
    (NAPE, 1.45, (0.540, 0.840)),
    (RIGHT_HAND, 1.15, (0.540, 0.010)),
    (LEFT_HAND, 1.15, (0.770, 0.010)),
)
# plain patches of the map for the inside of the mouth: their middles, half size, colours
MOUTH, TEETH, PATCH = (0.65, 0.45), (0.8, 0.45), 0.05
UPPER_LASHES = 0.4  # MPFB's lower ones are as thick as the upper ones, which looks painted on
MOUTH_COLOR, TEETH_COLOR = (0.16, 0.045, 0.04), (0.66, 0.6, 0.53)


def move_uv(u, v):
    """Our place for a point of MPFB's skin layout, or None for skin that never shows."""
    for (left, bottom, right, top), scale, (x, y) in LAYOUT:
        if left <= u <= right and bottom <= v <= top:
            return x + (u - left) * scale, y + (v - bottom) * scale
    return None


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


def skin(character):
    folder = os.path.dirname(mpfb_api.asset("skins", FACES[character]["skin"]) + "/")
    source = load(next(os.path.join(folder, f) for f in sorted(os.listdir(folder)) if f.endswith(".png")))
    made = np.empty((SIZE, SIZE, 4), dtype=np.float32)
    left, bottom, right, top = HEAD
    height, width = source.shape[:2]
    cheek = source[int((bottom + 0.35 * (top - bottom)) * height), int((left + right) / 2 * width)]
    made[:] = cheek
    v, u = (np.mgrid[0:SIZE, 0:SIZE] + 0.5) / SIZE
    for (left, bottom, right, top), scale, (x, y) in LAYOUT:
        inside = (u >= x) & (u <= x + (right - left) * scale) & (v >= y) & (v <= y + (top - bottom) * scale)
        made[inside] = sample(source, left + (u[inside] - x) / scale, bottom + (v[inside] - y) / scale)
    for (x, y), colour in ((MOUTH, MOUTH_COLOR), (TEETH, TEETH_COLOR)):
        made[(abs(u - x) < PATCH) & (abs(v - y) < PATCH), :3] = colour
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


def calm(pixels):
    """MPFB's brown is a glowing red; people's is dark and nearly grey."""
    colour = pixels[..., :3]
    grey = colour.mean(axis=2, keepdims=True)
    vivid = np.clip((colour.max(axis=2, keepdims=True) - colour.min(axis=2, keepdims=True)) / 0.3, 0, 1)
    pixels[..., :3] = colour * (1 - vivid) + grey * np.array((1.15, 0.8, 0.58)) * vivid
    return pixels


def picture(folder):
    return next(os.path.join(folder, f) for f in sorted(os.listdir(folder)) if f.endswith("_diffuse.png") or f == os.path.basename(folder) + ".png")


if __name__ == "__main__":
    mpfb_api.enable()
    for character in FACES:
        skin(character)
    for brows in sorted({face["brows"] for face in FACES.values()}):
        tintable(brows, picture(mpfb_api.asset("eyebrows", brows)))
    tintable("eyelashes01", picture(mpfb_api.asset("eyelashes", "eyelashes01")), UPPER_LASHES)
    for eyes in sorted({face["eyes"] for face in FACES.values()}):
        save("eye_" + eyes, calm(shrink(load(mpfb_api.asset("eyes", "materials", eyes + "_eye.png")), 512)))
    for style in HAIR:
        tintable("hair_" + style, picture(mpfb_api.asset("hair", style)))
