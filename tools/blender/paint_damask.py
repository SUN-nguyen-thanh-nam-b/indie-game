"""Paint the damask wallpaper textures: three colourways, each with a peeling variant.

Run with:
    blender -b --factory-startup -P tools/blender/paint_damask.py -- Assets/Game/Art/Textures
Writes <role>/<role>_Color.jpg, _NormalGL.jpg, _Roughness.jpg and the same under <role>_peeling/.
"""
import os
import sys

import bpy
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import damask_motif as motif  # noqa: E402

SIZE = 2048
COLOURWAYS = {
    "wall_damask_red": ((0.27, 0.05, 0.05), (0.42, 0.1, 0.08)),
    "wall_damask_green": ((0.11, 0.16, 0.09), (0.2, 0.27, 0.15)),
    "wall_damask_navy": ((0.06, 0.08, 0.16), (0.13, 0.16, 0.27)),
}
PEELED = 0.2
PLASTER = np.array((0.6, 0.55, 0.46))
BACKING = np.array((0.74, 0.68, 0.56))


def save(name, folder, pixels, data):
    os.makedirs(folder, exist_ok=True)
    height, width = pixels.shape[:2]
    image = bpy.data.images.new(name, width, height, alpha=False)
    image.colorspace_settings.name = "Non-Color" if data else "sRGB"
    rgba = np.concatenate([np.clip(pixels, 0, 1), np.ones((height, width, 1))], axis=-1)
    image.pixels.foreach_set(rgba.astype(np.float32).ravel())
    image.filepath_raw = os.path.join(folder, f"{name}.jpg")
    image.file_format = "JPEG"
    bpy.context.scene.render.image_settings.quality = 92
    image.save()
    bpy.data.images.remove(image)


def paper_fields():
    pattern = motif.damask(SIZE)
    fibre = motif.fbm(SIZE, 64, 7, octaves=3)
    blotch = motif.fbm(SIZE, 6, 3)
    streaks = motif.fbm(SIZE, 4, 19)
    return pattern, fibre, blotch, streaks


def paint(role, ground, ink, fields, peel):
    pattern, fibre, blotch, streaks = fields
    mix = pattern[..., None]
    colour = np.array(ground) * (1 - mix) + np.array(ink) * mix
    colour *= (0.9 + 0.2 * fibre[..., None]) * (0.92 + 0.12 * blotch[..., None])
    rough = 0.55 * (1 - pattern) + 0.82 * pattern + 0.08 * (fibre - 0.5)
    height = motif.blur(pattern, 2) * 0.6 + fibre * 0.12

    if peel is not None:
        torn, rim = peel
        plaster = PLASTER * (0.8 + 0.3 * motif.fbm(SIZE, 24, 41)[..., None])
        colour = colour * (1 - torn[..., None]) + plaster * torn[..., None]
        colour = colour * (1 - rim[..., None]) + BACKING * rim[..., None]
        stain = np.clip((streaks - 0.55) * 4, 0, 1)[..., None] * 0.35
        colour *= 1 - stain
        rough = rough * (1 - torn) + 0.92 * torn
        height = height * (1 - torn) + rim * 0.9 - torn * 0.4

    normal = motif.normal_from_height(height, 6.0)
    suffix = "_peeling" if peel is not None else ""
    folder = os.path.join(ROOT, role + suffix)
    save(f"{role}{suffix}_Color", folder, colour, False)
    save(f"{role}{suffix}_NormalGL", folder, normal * 0.5 + 0.5, True)
    save(f"{role}{suffix}_Roughness", folder, np.repeat(np.clip(rough, 0, 1)[..., None], 3, axis=-1), True)
    print(f"painted {role}{suffix}")


def peel_fields():
    shape = motif.fbm(SIZE, 5, 23) + 0.08 * motif.fbm(SIZE, 40, 29)
    cut = np.quantile(shape, 1 - PEELED)
    torn = np.clip((shape - cut) / 0.012, 0, 1)
    rim = np.clip(1 - np.abs(shape - cut + 0.012) / 0.01, 0, 1) * (1 - torn)
    return torn, rim


if __name__ == "__main__":
    ROOT = os.path.abspath(sys.argv[sys.argv.index("--") + 1])
    fields = paper_fields()
    peel = peel_fields()
    for role, (ground, ink) in COLOURWAYS.items():
        paint(role, ground, ink, fields, None)
        paint(role, ground, ink, fields, peel)
