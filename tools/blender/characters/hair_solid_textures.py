"""Maps for hair that is solid, not cards: tight coils, and plaits. Grey colour with smoothness in alpha, and a normal map.

blender -b -P tools/blender/characters/hair_solid_textures.py
"""
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from outfit_textures import SIZE, grid, noise, write  # noqa: E402

# left and right of each plait on the map; both run on without end from bottom to top. ROW lies on the scalp and shows it at
# its edges; ROUND goes once round a plait that hangs, front and back.
ROW, ROUND = (0.0, 0.5), (0.5, 1.0)
LINKS = 8  # per tile
COILS, COIL = 5200, 26  # how many, and their radius in pixels


def relief(height, strength):
    dx = (np.roll(height, -1, 1) - np.roll(height, 1, 1)) * strength
    dy = (np.roll(height, -1, 0) - np.roll(height, 1, 0)) * strength
    length = np.sqrt(dx ** 2 + dy ** 2 + 1)
    return np.dstack([-dx / length, -dy / length, 1 / length]) * 0.5 + 0.5


def coils():
    """Little rings of hair thrown over each other."""
    random = np.random.default_rng(7)
    height = np.zeros((SIZE, SIZE), dtype=np.float32)
    span = np.arange(-COIL - 8, COIL + 9)
    y, x = np.meshgrid(span, span, indexing="ij")
    for i in range(COILS):
        radius, squash, lean = random.uniform(0.35, 0.85) * COIL, random.uniform(0.45, 1), random.uniform(0, np.pi)
        along, across = x * np.cos(lean) + y * np.sin(lean), (y * np.cos(lean) - x * np.sin(lean)) / squash
        far, turn = np.hypot(along, across), np.arctan2(across, along)
        ring = np.sqrt(np.clip(1 - ((far - radius * (1 - 0.35 * (turn / np.pi + 1) / 2)) / 5.0) ** 2, 0, 1))  # a spiral, so it never closes
        level = 0.45 * i / COILS + 0.16 * np.sin(turn + random.uniform(0, 6.3))
        rows, columns = (y + random.integers(SIZE)) % SIZE, (x + random.integers(SIZE)) % SIZE
        height[rows, columns] = np.maximum(height[rows, columns], np.where(ring > 0, ring * 0.35 + level, 0))
    deep = np.clip((height - 0.25) / 0.65, 0, 1)
    grey = 0.16 + 0.60 * deep ** 1.6 + 0.10 * noise(9, 5)
    write("hair_coils", np.clip(grey, 0.05, 1), relief(height + 0.6 * noise(14, 6), 4.5), 0.08 + 0.14 * deep)


def plait(x, v, phase=0.0):
    """Height of a three-strand plait and the hairs along its strands; x is -1 to 1 across it."""
    side = np.where(x < 0, 0.5, 0.0)
    along = (v * LINKS + side + phase + 0.75 * np.abs(x) ** 0.8) % 1
    strand = np.sqrt(np.clip(1 - (2 * along - 1) ** 2, 0, 1))
    round_ = np.sqrt(np.clip(1 - x ** 2, 0, 1))
    hairs = sum(size * np.sin(2 * np.pi * (along * often + start)) for size, often, start in ((0.5, 5, 0.1), (0.4, 9, 0.4), (0.3, 16, 0.7)))
    return strand * (0.35 + 0.65 * round_), hairs


def plaits():
    u, v = grid()
    left = u < ROW[1]
    row = np.clip((u - 0.25) / 0.225, -1, 1)
    hanging = ((u - ROUND[0]) * 4 % 1) * 2 - 1
    height, hairs = plait(np.where(left, row, hanging), v, np.where(u > 0.75, 0.25, 0))
    fuzz = 0.05 * noise(170, 11)
    grey = 0.12 + 0.46 * height + 0.07 * hairs * height + fuzz
    skin = left * np.clip((np.abs(u - 0.25) - 0.226) / 0.012, 0, 1)
    grey = grey * (1 - skin) + (0.62 + fuzz) * skin
    full = height + 0.05 * hairs + fuzz
    write("hair_plaits", np.clip(grey, 0.05, 1), relief(full, 6.0), np.where(skin > 0.5, 0.2, 0.12 + 0.22 * height))


if __name__ == "__main__":
    coils()
    plaits()
