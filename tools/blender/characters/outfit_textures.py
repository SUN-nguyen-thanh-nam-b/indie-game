"""Tileable 1K cloth maps for the characters: grey colour (tinted per garment) with smoothness in alpha, plus a normal map.

blender -b -P tools/blender/characters/outfit_textures.py
Woven cloths come from CC0 photos (tools/art/fetch_polyhaven.py); knits are drawn here.
"""
import os
import sys

import bpy
import numpy as np

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "../../.."))
TEXTURES = os.path.join(ROOT, "Assets/Game/Art/Textures")
OUT = os.path.join(TEXTURES, "characters")
CACHE = os.path.join(ROOT, ".cache/polyhaven")
SIZE = 1024
MEAN = 0.72
SEWN = ("shell", "denim", "wool")  # with a felled seam up the middle: two tiles go round a leg or a sleeve, so it runs up both sides
# name: (folder, file prefix, contrast of the photo that is kept)
PHOTOS = {
    "shell": (f"{CACHE}/stretch_poplin", "stretch_poplin", 0.5),
    "puff": (f"{CACHE}/stretch_poplin", "stretch_poplin", 0.5),
    "denim": (f"{CACHE}/denim_fabric_05", "denim_fabric_05", 0.8),
    "corduroy": (f"{CACHE}/ribbed_corduroy", "ribbed_corduroy", 0.8),
    "fleece": (f"{CACHE}/polar_fleece", "polar_fleece", 0.8),
    "wool": (f"{TEXTURES}/wool_herringbone", "poly_wool_herringbone", 0.7),
    "hide": (f"{TEXTURES}/leather", "Leather037_1K-JPG", 0.9),
}


def load(path):
    image = bpy.data.images.load(path)
    image.colorspace_settings.name = "Non-Color"
    if tuple(image.size) != (SIZE, SIZE):
        image.scale(SIZE, SIZE)
    pixels = np.empty(SIZE * SIZE * 4, dtype=np.float32)
    image.pixels.foreach_get(pixels)
    pixels = pixels.reshape(SIZE, SIZE, 4)
    bpy.data.images.remove(image)
    return pixels


def save(name, pixels, alpha):
    image = bpy.data.images.new(name, SIZE, SIZE, alpha=alpha)
    image.colorspace_settings.name = "Non-Color"
    image.alpha_mode = "CHANNEL_PACKED"
    image.pixels.foreach_set(np.clip(pixels, 0, 1).astype(np.float32).ravel())
    image.file_format = "PNG"
    image.filepath_raw = os.path.join(OUT, name + ".png")
    image.save()
    bpy.data.images.remove(image)


def write(name, grey, normal, smoothness):
    color = np.dstack([grey, grey, grey, np.broadcast_to(smoothness, grey.shape)])
    save(f"{name}_Color", color, True)
    save(f"{name}_Normal", np.dstack([normal, np.ones_like(grey)]), False)
    print(f"{name}: mean {grey.mean():.2f}, smoothness {np.mean(smoothness):.2f}")


def photo(name):
    folder, prefix, contrast = PHOTOS[name]
    color, normal, rough = (load(f"{folder}/{prefix}_{kind}.jpg") for kind in ("Color", "NormalGL", "Roughness"))
    grey = color[..., :3] @ np.array([0.3, 0.6, 0.1], dtype=np.float32)
    grey = MEAN * (1 + (grey / grey.mean() - 1) * contrast)
    normal = normal[..., :3]
    if name in SEWN:
        grey, normal = sewn(grey, normal)
    write(name, np.clip(grey, 0.05, 1), normal, 1 - rough[..., 0])


def grid():
    v, u = np.mgrid[0:SIZE, 0:SIZE] / SIZE
    return u.astype(np.float32), v.astype(np.float32)


def noise(cells, seed):
    """Smooth tileable noise in -1..1."""
    spectrum = np.fft.fft2(np.random.default_rng(seed).standard_normal((SIZE, SIZE)))
    f = np.fft.fftfreq(SIZE) * SIZE
    fall = np.exp(-(f[:, None] ** 2 + f[None, :] ** 2) / (2 * cells ** 2))
    field = np.real(np.fft.ifft2(spectrum * fall))
    return field / np.abs(field).max()


def threads(seed):
    """Uneven yarn, -1..1: streaks some 5 mm apart that run along and across, enough to tell cloth from clay at 3 m."""
    field = 0
    for turned in (False, True):
        spectrum = np.fft.fft2(np.random.default_rng(seed + turned).standard_normal((SIZE, SIZE)))
        f = np.fft.fftfreq(SIZE) * SIZE
        across, along = f[None, :], f[:, None]
        streaks = np.real(np.fft.ifft2(spectrum * np.exp(-((across / 60) ** 2 + (along / 8) ** 2) / 2)))
        field = field + (streaks.T if turned else streaks)
    return field / (3 * field.std())


def sewn(grey, normal):
    """Slubs, and a seam 11 mm wide with a row of stitches along each edge."""
    u, v = grid()
    away = np.abs(u - 0.5) * SIZE
    fold = 1 / (1 + np.exp((away - 21) / 1.2))
    row = np.exp(-(((away - 14) / 1.8) ** 2)) * (np.abs((v * 64) % 1 - 0.5) < 0.36)
    ditch = np.exp(-(((away - 23) / 2.5) ** 2))
    height = 3.0 * fold + 1.3 * row
    tilt = np.dstack([np.roll(height, 1, 1) - np.roll(height, -1, 1), np.roll(height, 1, 0) - np.roll(height, -1, 0)]) * 0.35
    bent = normal * 2 - 1
    bent = np.dstack([bent[..., :2] + tilt, bent[..., 2]])
    bent /= np.linalg.norm(bent, axis=2, keepdims=True)
    return grey * (1 + 0.07 * threads(7)) * (1 - 0.45 * ditch) * (1 + 0.28 * row), bent * 0.5 + 0.5


def stitches(u, v, columns, rows):
    """Height of V-shaped knit stitches: two slanted strands per column."""
    across = 2 * ((u * columns) % 1) - 1
    along = (v * rows + 0.9 * np.abs(across)) % 1
    strand = np.sqrt(np.clip(1 - (2 * along - 1) ** 2, 0, 1))
    side = 1 - np.abs(2 * np.abs(across) - 1) ** 3
    ply = 0.08 * np.sin(2 * np.pi * (along * 3 + np.abs(across) * 2))
    return strand * (0.35 + 0.65 * side) + ply * side


def knit(name, columns, rows, relief):
    """relief(u, v) is the large shape under the stitches: flat, ribs or cables."""
    u, v = grid()
    height = 0.55 * stitches(u, v, columns, rows) + relief(u, v) + 0.06 * noise(200, 3) + 0.05 * noise(12, 4)
    dx = (np.roll(height, -1, 1) - np.roll(height, 1, 1)) * 5.0
    dy = (np.roll(height, -1, 0) - np.roll(height, 1, 0)) * 5.0
    length = np.sqrt(dx ** 2 + dy ** 2 + 1)
    normal = np.dstack([-dx / length, -dy / length, 1 / length]) * 0.5 + 0.5
    grey = MEAN + 0.1 * (height - height.mean()) / height.std()
    write(name, np.clip(grey, 0.05, 1), normal, 0.08)


def ribs(count):
    return lambda u, v: 1.1 * np.clip(1.5 * np.cos(2 * np.pi * u * count), -0.7, 1)


def cables(u, v):
    """Two rope cables per tile, each of two strands that cross over."""
    x = (u * 2) % 1 - 0.5
    twist = 2 * np.pi * v * 3
    height = np.zeros_like(u)
    for phase in (0, np.pi):
        centre = 0.11 * np.sin(twist + phase)
        strand = np.sqrt(np.clip(1 - ((x - centre) / 0.12) ** 2, 0, 1))
        height = np.maximum(height, strand * (1.7 + 0.6 * np.cos(twist + phase)))
    border = np.exp(-(((np.abs(x) - 0.33) / 0.035) ** 2)) * 0.9
    return np.maximum(height, border)


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    only = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else PHOTOS
    for cloth in only:
        photo(cloth)
    if "--" in sys.argv:
        sys.exit()
    knit("knit", 20, 26, lambda u, v: 0)
    knit("rib", 20, 26, ribs(10))
    knit("cable", 32, 42, cables)
