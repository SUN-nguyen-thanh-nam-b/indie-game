"""Paint decayed variants of the CC0 plaster, tile and wood textures for the heavy (most haunted) rooms.

Run with:
    blender -b --factory-startup -P tools/blender/paint_decay.py -- Assets/Game/Art/Textures
Reads <role>/*_Color/_NormalGL/_Roughness.jpg and writes <role>_peeling/<role>_peeling_*.jpg.
Every field tiles, so the decayed texture repeats like its source (one tile = 2 m in the house).
"""
import glob
import os
import sys

import bpy
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import damask_motif as motif  # noqa: E402
from paint_damask import save  # noqa: E402

MORTAR = np.array((0.46, 0.42, 0.36))
GRIME = np.array((0.36, 0.3, 0.2))
TILES_PER_SIDE = 6


def load(folder, suffix):
    path = glob.glob(os.path.join(folder, f"*{suffix}"))[0]
    image = bpy.data.images.load(path)
    width, height = image.size
    pixels = np.array(image.pixels[:], dtype=np.float64).reshape(height, width, 4)[..., :3]
    bpy.data.images.remove(image)
    return pixels


def crack_lines(size, cells, seed, width, coverage):
    """Jagged crack network: edges of a tileable Voronoi diagram, warped by noise, kept in patches."""
    rng = np.random.default_rng(seed)
    points = rng.random((cells, cells, 2))
    x, y = motif.tile_coords(size)
    x = x + 0.02 * (motif.fbm(size, 16, seed + 1) - 0.5)
    y = y + 0.02 * (motif.fbm(size, 16, seed + 2) - 0.5)
    gx, gy = x * cells, y * cells
    ix, iy = np.floor(gx).astype(int), np.floor(gy).astype(int)
    first, second = np.full(x.shape, 9.0), np.full(x.shape, 9.0)
    for dx in (-1, 0, 1):
        for dy in (-1, 0, 1):
            cx, cy = ix + dx, iy + dy
            point = points[cy % cells, cx % cells]
            d = np.hypot(cx + point[..., 0] - gx, cy + point[..., 1] - gy)
            second = np.minimum(second, np.maximum(first, d))
            first = np.minimum(first, d)
    line = np.clip(1 - (second - first) / width, 0, 1) ** 2
    patch = motif.fbm(size, 3, seed + 50)
    keep = np.clip((patch - np.quantile(patch, 1 - coverage)) / 0.05, 0, 1)
    return line * keep


def vertical_smear(field, rows):
    """Box-blur along the image height with wrap-around, so stains run down the wall and still tile."""
    total = np.cumsum(np.concatenate([field[-rows:], field]), axis=0)
    return (total[rows:] - total[:-rows]) / rows


def patches(size, base, seed, share):
    shape = motif.fbm(size, base, seed) + 0.1 * motif.fbm(size, base * 8, seed + 7)
    cut = np.quantile(shape, 1 - share)
    hole = np.clip((shape - cut) / 0.01, 0, 1)
    rim = np.clip(1 - np.abs(shape - cut + 0.01) / 0.012, 0, 1) * (1 - hole)
    return hole, rim


def plaster(color, rough, size):
    drips = vertical_smear(motif.fbm(size, 96, 61, octaves=2), size // 4)
    streak = np.clip((drips - 0.52) * 9, 0, 1) * np.clip((motif.fbm(size, 4, 63) - 0.3) * 2.5, 0, 1)
    damp = np.clip((motif.fbm(size, 5, 65) - 0.5) * 3, 0, 1)
    cracks = crack_lines(size, 7, 67, 0.03, 0.4)
    flake, rim = patches(size, 40, 69, 0.06)
    cluster = np.clip((motif.fbm(size, 3, 77) - 0.52) * 6, 0, 1)
    flake, rim = flake * cluster, rim * cluster
    scratch_coat = np.array((0.46, 0.41, 0.34)) * (0.8 + 0.35 * motif.fbm(size, 40, 75)[..., None])

    color = color * (1 - streak[..., None] * np.array((0.18, 0.26, 0.4)))
    color = color * (1 - 0.3 * damp[..., None] * np.array((1.0, 0.92, 1.05)))
    color = color * (1 - 0.55 * cracks[..., None])
    color = color * (1 - rim[..., None] * 0.15) + rim[..., None] * 0.08
    color = color * (1 - flake[..., None]) + scratch_coat * flake[..., None]
    rough = np.clip(rough + 0.1 * streak - 0.1 * damp, 0, 1) * (1 - flake) + 0.9 * flake
    height = -cracks * 0.6 + rim * 0.4 - flake * 0.5
    return color, rough, height, flake


def tiles(color, rough, size):
    x, y = motif.tile_coords(size)
    cell = np.floor(x * TILES_PER_SIDE) + TILES_PER_SIDE * np.floor(y * TILES_PER_SIDE)
    rng = np.random.default_rng(81)
    per_tile = rng.random(TILES_PER_SIDE ** 2)
    shards = np.clip((motif.fbm(size, 24, 79, octaves=3) - 0.62) * 25, 0, 1)
    missing = np.isin(cell, np.argsort(per_tile)[:2]) * (1 - shards)
    tone = (0.78 + 0.25 * per_tile[cell.astype(int)])[..., None]
    gx, gy = (x * TILES_PER_SIDE) % 1, (y * TILES_PER_SIDE) % 1
    grout = np.clip(1 - np.minimum(np.minimum(gx, 1 - gx), np.minimum(gy, 1 - gy)) / 0.03, 0, 1)
    grime = np.clip((motif.fbm(size, 6, 83) - 0.45) * 2.5, 0, 1)
    cracks = crack_lines(size, 10, 85, 0.04, 0.35)
    chips = np.clip((motif.fbm(size, 40, 87, octaves=2) - 0.78) * 12, 0, 1) * grout

    dirty = color * tone
    dirty = dirty * (1 - 0.45 * grime[..., None]) + GRIME * 0.45 * grime[..., None]
    dirty = dirty * (1 - 0.6 * grout[..., None] * (0.4 + grime[..., None]))
    dirty = dirty * (1 - 0.75 * cracks[..., None])
    dirty = dirty * (1 - chips[..., None]) + MORTAR * chips[..., None]
    lumps = motif.fbm(size, 50, 89, octaves=3)
    bed = MORTAR * (0.7 + 0.5 * lumps[..., None]) * (1 - 0.4 * grout[..., None])
    dirty = dirty * (1 - missing[..., None]) + bed * missing[..., None]
    rough = np.clip(rough + 0.25 * grime, 0, 1) * (1 - missing) + 0.95 * missing
    height = -cracks * 0.5 - chips * 0.6 - missing * 1.0 + 0.4 * lumps * missing
    return dirty, rough, height, missing


def wood(color, rough, size):
    stain = motif.fbm(size, 5, 91)
    wet = np.clip((stain - 0.58) * 5, 0, 1)
    tide = np.clip(1 - np.abs(stain - 0.6) / 0.006, 0, 1)
    mottle = motif.fbm(size, 80, 99, octaves=2)
    rot = np.clip((motif.fbm(size, 7, 93) + 0.25 * mottle - 0.86) * 10, 0, 1) * 0.85
    scuff = np.clip((vertical_smear(motif.fbm(size, 256, 95, octaves=1), size // 6) - 0.56) * 20, 0, 1)
    scuff *= np.clip((motif.fbm(size, 3, 96) - 0.45) * 4, 0, 1)
    grime = np.clip((motif.fbm(size, 9, 97) - 0.4) * 2, 0, 1)

    color = color * (1 - 0.35 * wet[..., None]) * (1 - 0.35 * tide[..., None])
    color = color * (1 - 0.25 * grime[..., None]) + GRIME * 0.15 * grime[..., None]
    rotten = np.array((0.13, 0.1, 0.07)) * (0.6 + 0.8 * mottle[..., None])
    color = color * (1 - rot[..., None]) + rotten * rot[..., None]
    color = color * (1 - scuff[..., None] * 0.25) + scuff[..., None] * 0.1
    rough = np.clip(rough - 0.2 * wet + 0.15 * grime, 0, 1) * (1 - rot) + 0.95 * rot
    height = -rot * (0.6 + 0.4 * mottle) - scuff * 0.2 + tide * 0.1
    return color, rough, height, rot


def decay(root, role, painter):
    source = os.path.join(root, role)
    color, normal, rough = (load(source, s) for s in ("_Color.jpg", "_NormalGL.jpg", "_Roughness.jpg"))
    size = color.shape[0]
    color, rough_out, height, replaced = painter(color, rough[..., 0], size)
    base = normal * 2 - 1
    bump = motif.normal_from_height(height, 5.0)
    mixed = base * (1 - replaced[..., None]) + np.array((0.0, 0.0, 1.0)) * replaced[..., None]
    mixed[..., :2] += bump[..., :2]
    mixed /= np.linalg.norm(mixed, axis=-1, keepdims=True)
    name = f"{role}_peeling"
    folder = os.path.join(root, name)
    save(f"{name}_Color", folder, color, False)
    save(f"{name}_NormalGL", folder, mixed * 0.5 + 0.5, True)
    save(f"{name}_Roughness", folder, np.repeat(rough_out[..., None], 3, axis=-1), True)
    print(f"painted {name}")


if __name__ == "__main__":
    ROOT = os.path.abspath(sys.argv[sys.argv.index("--") + 1])
    decay(ROOT, "wall_plaster", plaster)
    decay(ROOT, "floor_tiles", tiles)
    decay(ROOT, "floor_wood", wood)
