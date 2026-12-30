"""Maps for hair made of cards, long and short: grey strands with a cut-out alpha; the colour comes from the material.

blender -b -P tools/blender/characters/hair_textures.py
"""
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from face_textures import SIZE, save  # noqa: E402

# left, right of each strip; roots at v 0, tips at v 1. The scalp strip is SCALP_LENGTH metres long and half as wide.
SCALP, SCALP_LENGTH = (0.004, 0.496), 0.30
DENSE = ((0.508, 0.604), (0.612, 0.708))
UNDER = (0.716, 0.812)
WISPY = ((0.820, 0.894), (0.902, 0.976))
BAND = (0.984, 0.998)
# the map for short hair: a cap that starts within a centimetre, blunt locks, thin locks
CAP, CAP_LENGTH, CAP_FUZZ = SCALP, 0.16, 0.055
BLUNT = ((0.508, 0.604), (0.612, 0.708), (0.716, 0.812))
THIN = ((0.820, 0.894), (0.902, 0.976))


def bell(at, middle, width):
    return np.exp(-((at - middle) / width) ** 2)


class Strip:
    """One strip of the map, painted hair by hair from the deepest to the topmost."""

    def __init__(self, strip, seed):
        self.left, self.right = (round(edge * SIZE) for edge in strip)
        self.width = self.right - self.left
        self.value = np.zeros((SIZE, self.width), dtype=np.float32)
        self.alpha = np.zeros((SIZE, self.width), dtype=np.float32)
        self.random = np.random.default_rng(seed)

    def hair(self, start, end, across, thick, value):
        """across, thick (pixels) and value are given for every row of the strip, 0 the root."""
        rows = np.arange(max(0, int(start * SIZE)), min(SIZE, int(end * SIZE)))
        middle, half, shade = across[rows], thick[rows] / 2, value[rows]
        for step in range(-3, 4):
            columns = np.floor(middle).astype(int) + step
            cover = np.clip(half + 0.5 - np.abs(columns + 0.5 - middle), 0, 1)
            inside = (columns >= 0) & (columns < self.width) & (cover > 0)
            spot = rows[inside], columns[inside]
            self.value[spot] += (shade[inside] - self.value[spot]) * np.where(self.alpha[spot] > 0, cover[inside], 1)
            self.alpha[spot] = np.maximum(self.alpha[spot], cover[inside])

    def close(self, start):
        """Fill the gaps past this height, so no skin shows between the hairs."""
        gaps = self.alpha[int(start * SIZE):] < 1
        self.value[int(start * SIZE):][gaps] = np.maximum(self.value[int(start * SIZE):][gaps], 0.14)
        self.alpha[int(start * SIZE):] = 1

    def lay(self, made):
        empty = self.alpha == 0
        made[:, self.left:self.right, :3] = np.where(empty, self.value[~empty].mean(), self.value)[..., None]
        made[:, self.left:self.right, 3] = self.alpha


def wander(random, v, size):
    """A lazy sideways drift, in pixels."""
    return size * (np.sin(v * random.uniform(2, 5) + random.uniform(0, 6.3)) + 0.4 * np.sin(v * random.uniform(7, 13) + random.uniform(0, 6.3)))


def scalp(v, count=2600, fuzz=0.10):
    """Combed-back hair: thin at the hairline, solid behind it, with a sheen that breaks from strand to strand."""
    strip = Strip(SCALP, 3)
    random = strip.random
    locks = [(random.uniform(0, strip.width), random.uniform(0.72, 1.18), wander(random, v, 5), random.uniform(-0.05, 0.05)) for _ in range(46)]
    for i in range(count):
        depth = i / count
        x = random.uniform(-4, strip.width + 4)
        middle, tone, drift, shift = min(locks, key=lambda lock: abs(lock[0] - x))
        gather = (middle - x) * 0.35 * bell(v, 0.35 + shift, 0.3) * depth
        shade = (0.17 + 0.46 * depth ** 1.5) * tone * random.uniform(0.72, 1.28)
        shine = 1 + random.uniform(0.1, 0.75) * bell(v, 0.33 + shift + random.normal(0, 0.03), 0.10)
        root = 0.55 + 0.45 * np.clip(v / 0.20, 0, 1)
        start = 0.012 + fuzz * random.random() ** 0.25
        strip.hair(start, 1, x + gather + drift + wander(random, v, 1.6), np.clip((v - start) * 60, 0.5, random.uniform(1.3, 2.6)), shade * shine * root)
    strip.close(fuzz + 0.005)
    return strip


def lock(strip_at, v, seed, count, clumps, spread, light=1.0, reach=(0.55, 1.0), root=0.50, shine=0.5, sown=(0.15, 0.35)):
    """A lock that splits into clumps, each thinning to a few hairs; spread is how much of the strip the tips cover,
    sown how far down hairs start and how evenly."""
    strip = Strip(strip_at, seed)
    random = strip.random
    middle, half = strip.width / 2, strip.width / 2 - 3
    ends = [((2 * (k + 0.5) / clumps - 1) + random.uniform(-0.12, 0.12), random.uniform(0.80, 1.0), random.uniform(0.78, 1.15), wander(random, v, 2.5)) for k in range(clumps)]
    for i in range(count):
        depth = i / count
        across = np.clip(random.normal(0, 0.55), -1, 1) if random.random() < 0.4 else random.uniform(-1, 1)
        tip, length, tone, drift = ends[int(np.clip((across + 1) / 2 * clumps, 0, clumps - 1))]
        stray = random.random() < 0.06
        end = random.uniform(*reach) * length
        target = tip * spread + (random.normal(0, 0.22) if stray else (across - tip) * 0.12)
        pull = np.clip(v / end, 0, 1) ** 1.3
        x = middle + half * (across * (1 - pull) + target * pull) + drift * v + wander(random, v, 0.8)
        shade = (0.20 + 0.48 * depth ** 1.3) * tone * light * random.uniform(0.72, 1.28)
        glint = 1 + random.uniform(0.1, 0.1 + shine) * bell(v, 0.36 + random.normal(0, 0.035), 0.13)
        rise = root + (1 - root) * np.clip(v / 0.22, 0, 1)
        thick = random.uniform(1.4, 2.6) * np.clip((end - v) / 0.22, 0.42, 1)
        strip.hair(sown[0] * random.random() ** sown[1], end, x, thick, shade * glint * rise)
    return strip


def paint(name, strips, band=None):
    made = np.zeros((SIZE, SIZE, 4), dtype=np.float32)
    for strip in strips:
        strip.lay(made)
    if band:
        left, right = (round(edge * SIZE) for edge in band)
        made[:, left:right] = (0.16, 0.16, 0.16, 1)
    save(name, made)


def long_hair(v):
    yield scalp(v)
    yield from (lock(at, v, 11 + i, 520, 5 + i, 0.72) for i, at in enumerate(DENSE))
    yield lock(UNDER, v, 21, 560, 4, 0.8, light=0.6, reach=(0.7, 1.0))
    yield from (lock(at, v, 31 + i, 70, 4 + i, 0.8, reach=(0.6, 1.0)) for i, at in enumerate(WISPY))


def short_hair(v):
    yield scalp(v, fuzz=CAP_FUZZ)
    yield from (lock(at, v, 41 + i, 500, 3 + i, 0.80, reach=(0.72, 1.0), root=0.75, shine=0.25, sown=(0.26, 0.6)) for i, at in enumerate(BLUNT))
    yield from (lock(at, v, 51 + i, 110, 4 + i, 0.85, reach=(0.60, 1.0), root=0.75, shine=0.25, sown=(0.45, 0.8)) for i, at in enumerate(THIN))


if __name__ == "__main__":
    heights = (np.arange(SIZE) + 0.5) / SIZE
    paint("hair_strands", long_hair(heights), BAND)
    paint("hair_short", short_hair(heights))
