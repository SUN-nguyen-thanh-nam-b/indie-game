"""Paint the oriental rug textures: two colourways, each with a worn variant for heavily decayed rooms.

Run with:
    blender -b --factory-startup -P tools/blender/paint_rug.py -- Assets/Game/Art/Textures
Writes <role>/<role>_Color.jpg, _NormalGL.jpg, _Roughness.jpg and the same under <role>_peeling/.
One texture covers a whole rug (3 x 2 m), so it does not tile.
"""
import os
import sys

import bpy
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import damask_motif as damask  # noqa: E402
import rug_motif as motif  # noqa: E402

WIDTH, HEIGHT = 2048, 1366
LENGTH, ACROSS = 3.0, 2.0
WARP = np.array((0.58, 0.51, 0.39))
COLOURWAYS = {
    "rug_medallion_red": {
        motif.FIELD: (0.27, 0.05, 0.04), motif.BORDER: (0.05, 0.06, 0.13), motif.LINE: (0.52, 0.46, 0.35),
        motif.GUARD: (0.36, 0.24, 0.08), motif.MEDALLION: (0.05, 0.06, 0.13), motif.ACCENT: (0.44, 0.31, 0.12),
        motif.CENTRE: (0.3, 0.06, 0.05), motif.TRELLIS: (0.18, 0.04, 0.035),
    },
    "rug_medallion_green": {
        motif.FIELD: (0.1, 0.14, 0.08), motif.BORDER: (0.25, 0.05, 0.05), motif.LINE: (0.5, 0.44, 0.33),
        motif.GUARD: (0.07, 0.08, 0.13), motif.MEDALLION: (0.25, 0.05, 0.05), motif.ACCENT: (0.43, 0.31, 0.13),
        motif.CENTRE: (0.1, 0.14, 0.08), motif.TRELLIS: (0.06, 0.09, 0.05),
    },
}


def save(name, folder, pixels, data):
    os.makedirs(folder, exist_ok=True)
    image = bpy.data.images.new(name, WIDTH, HEIGHT, alpha=False)
    image.colorspace_settings.name = "Non-Color" if data else "sRGB"
    rgba = np.concatenate([np.clip(pixels, 0, 1), np.ones((HEIGHT, WIDTH, 1))], axis=-1)
    image.pixels.foreach_set(rgba.astype(np.float32).ravel())
    image.filepath_raw = os.path.join(folder, f"{name}.jpg")
    image.file_format = "JPEG"
    bpy.context.scene.render.image_settings.quality = 92
    image.save()
    bpy.data.images.remove(image)


def pile_fields():
    knots = motif.fbm(WIDTH, HEIGHT, 340, 5, octaves=2)
    abrash = motif.fbm(WIDTH, HEIGHT, 3, 11, octaves=2)
    blotch = motif.fbm(WIDTH, HEIGHT, 8, 17)
    wear = motif.fbm(WIDTH, HEIGHT, 14, 23)
    stains = motif.fbm(WIDTH, HEIGHT, 5, 31)
    moth = motif.fbm(WIDTH, HEIGHT, 90, 37, octaves=2)
    return knots, abrash, blotch, wear, stains, moth


def paint(role, palette, label, x, y, fields, worn):
    knots, abrash, blotch, wear, stains, moth = fields
    colour = np.zeros((HEIGHT, WIDTH, 3))
    for key, rgb in palette.items():
        colour[label == key] = rgb
    colour = damask.blur(colour, 1)
    colour *= (0.84 + 0.32 * knots[..., None]) * (0.86 + 0.24 * abrash[..., None]) * (0.88 + 0.18 * blotch[..., None])
    height = knots * 0.6 + damask.blur((label != motif.FIELD).astype(float), 2) * 0.15
    rough = 0.82 + 0.1 * (knots - 0.5)

    if worn:
        bare = motif.worn_path(x, y, LENGTH, ACROSS, wear)
        holes = np.clip((moth - 0.8) * 25, 0, 1) * np.clip(bare * 2, 0, 1)
        bare = np.clip(bare + holes, 0, 1)
        grey = colour.mean(axis=-1, keepdims=True)
        colour = colour * 0.6 + (grey * 1.1 + 0.04) * 0.4
        warp = WARP * (0.85 + 0.25 * knots[..., None])
        colour = colour * (1 - bare[..., None] * 0.8) + warp * bare[..., None] * 0.8
        colour *= 1 - np.clip((stains - 0.6) * 3, 0, 1)[..., None] * 0.45
        height = height * (1 - bare) + knots * 0.15 * bare
        rough = rough + 0.06 * bare

    normal = damask.normal_from_height(height, 5.0)
    suffix = "_peeling" if worn else ""
    folder = os.path.join(ROOT, role + suffix)
    save(f"{role}{suffix}_Color", folder, colour, False)
    save(f"{role}{suffix}_NormalGL", folder, normal * 0.5 + 0.5, True)
    save(f"{role}{suffix}_Roughness", folder, np.repeat(np.clip(rough, 0, 1)[..., None], 3, axis=-1), True)
    print(f"painted {role}{suffix}")


if __name__ == "__main__":
    ROOT = os.path.abspath(sys.argv[sys.argv.index("--") + 1])
    fields = pile_fields()
    for index, (role, palette) in enumerate(COLOURWAYS.items()):
        label, x, y, _ = motif.labels(WIDTH, HEIGHT, LENGTH, ACROSS, border=0.2 + 0.04 * index, repeat=0.2 - 0.03 * index)
        paint(role, palette, label, x, y, fields, False)
        paint(role, palette, label, x, y, fields, True)
