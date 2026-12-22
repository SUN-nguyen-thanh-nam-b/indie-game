"""Decay dressing without colliders: cobwebs, mould patches, a vine, a weed tuft, roots and moss.

Unity space, front towards +Z (the wall is behind at -Z); `us.settle` puts each floor centre on the origin.
Wall pieces lie in the XY plane facing +Z, the ceiling patch faces down. Plain colours: dressing reads no wear.
"""
import math
import random

import unity_space as us
from overgrowth_geometry import blob, quad, sheet, strands, tube, web

WEB = ("web", (0.72, 0.72, 0.7))
STAIN = ("damp_stain", (0.09, 0.075, 0.05))
MOULD = ("mould", (0.05, 0.06, 0.035))
MOULD_DARK = ("mould_dark", (0.015, 0.02, 0.01))
IVY = ("ivy", (0.08, 0.15, 0.05))
IVY_DARK = ("ivy_dark", (0.05, 0.09, 0.03))
STEM = ("vine_stem", (0.17, 0.12, 0.07))
WEED = ("weed_dry", (0.24, 0.22, 0.1))
ROOT = ("root_bark", (0.2, 0.14, 0.09))
HOLE = ("wall_hole", (0.04, 0.035, 0.03))
MOSS = ("moss", (0.08, 0.13, 0.04))
MOSS_DRY = ("moss_dry", (0.15, 0.16, 0.07))


def cobweb():
    hub = (-0.21, 0.5, -0.21)
    ends = [(-0.29, 0.6, 0.29), (-0.29, 0.32, 0.21), (-0.29, 0.05, -0.29), (0.21, 0.32, -0.29), (0.29, 0.6, -0.29), (0.05, 0.6, 0.05)]
    return us.settle([sheet("Web", WEB, web(hub, ends, (0.58, 0.58, 0.58), fractions=(0.2, 0.42, 0.66, 0.9)))])


def cobweb_span():
    hub = (-0.2, 0.42, -0.2)
    ends = [(-0.6, 0.7, 0.6), (-0.6, 0.25, 0.45), (-0.6, 0.0, 0.05), (0.05, 0.0, -0.6), (0.45, 0.25, -0.6), (0.6, 0.7, -0.6), (0.0, 0.7, 0.0)]
    return us.settle([sheet("Span", WEB, web(hub, ends, (0.69, 0.2, 0.69)))])


def cobweb_drape():
    ends = [(-0.28, 0.0, 0.2), (0.0, 0.0, 0.21), (0.28, 0.0, 0.2), (0.22, 0.5, -0.225), (0.0, 0.48, -0.225), (-0.22, 0.5, -0.225)]
    return us.settle([sheet("Drape", WEB, web((0.0, 0.27, -0.02), ends, (0.0, 0.65, 0.76)))])


def mould(name, size, seed, facing=(0.0, 0.0, 1.0)):
    rng = random.Random(seed)
    w, h = size

    def spots(count, scale, spread, depth):
        def build(bm):
            for _ in range(count):
                at = (rng.uniform(-spread, spread) * w, rng.uniform(-spread, spread) * h)
                r = rng.uniform(0.5, 1.0) * scale
                blob(bm, at, (w * r, h * r), rng, depth, facing, points=12)
        return build

    parts = [sheet(f"{name}Stain", STAIN, lambda bm: blob(bm, (0.0, 0.0), (w / 2, h / 2), rng, 0.0, facing))]
    for i, (spec, count, scale, spread, depth) in enumerate(((MOULD, 4, 0.2, 0.2, 0.002), (MOULD_DARK, 14, 0.06, 0.3, 0.004))):
        parts.append(sheet(f"{name}{i}", spec, spots(count, scale, spread, depth)))
    return us.settle(parts)


def mould_patch_a():
    return mould("Streak", (0.6, 0.65), 3)


def mould_patch_b():
    return mould("Blotch", (1.0, 0.9), 5)


def mould_patch_c():
    return mould("Ceiling", (1.2, 1.0), 9, facing=(0.0, -1.0, 0.0))


def vine():
    rng = random.Random(4)

    def stem_path(start, heading, length, wiggle):
        points, (x, y), a = [], start, heading
        for _ in range(int(length / 0.06)):
            points.append((x, y, 0.012))
            a += rng.uniform(-wiggle, wiggle)
            x, y = x + math.sin(a) * 0.06, y + math.cos(a) * 0.06
        return [(max(-0.43, min(0.43, px)), max(0.0, min(1.55, py)), pz) for px, py, pz in points]

    paths = [stem_path((0.0, 0.0), -0.2, 1.6, 0.3), stem_path((0.02, 0.0), 0.35, 1.3, 0.3)]
    for i in range(10):
        trunk = paths[i % 2]
        base = trunk[min(3 + i * 2, len(trunk) - 1)]
        paths.append(stem_path(base[:2], (1 if i % 2 else -1) * rng.uniform(0.6, 1.3), rng.uniform(0.3, 0.6), 0.4))

    def stems(bm):
        for i, path in enumerate(paths):
            tube(bm, path, 0.009 if i < 2 else 0.005, sides=4)

    leaves = {IVY: [], IVY_DARK: []}
    for path in paths:
        for k, (x, y, _) in enumerate(path[1:]):
            side, s = (1 if k % 2 else -1), rng.uniform(0.045, 0.075)
            lean = rng.uniform(0.01, 0.05)
            leaves[IVY if rng.random() < 0.6 else IVY_DARK].append(
                [(x, y, 0.015), (x + side * s * 0.6, y + s * 0.4, 0.015 + lean), (x + side * s * 0.3, y + s * 1.1, 0.02 + lean),
                 (x - side * s * 0.25, y + s * 0.5, 0.015 + lean * 0.5)])
    parts = [sheet("Stems", STEM, stems)]
    parts += [sheet(f"Leaves{i}", spec, lambda bm, quads=quads: [quad(bm, q) for q in quads]) for i, (spec, quads) in enumerate(leaves.items())]
    return us.settle(parts)


def weed_tuft():
    rng = random.Random(8)

    def blades(bm, count, height):
        for _ in range(count):
            a, lean = rng.uniform(0, math.tau), rng.uniform(0.15, 0.5)
            h, w = height * rng.uniform(0.6, 1.0), rng.uniform(0.008, 0.014)
            dx, dz = math.cos(a), math.sin(a)
            px, pz = -dz * w, dx * w
            mid = (dx * lean * h * 0.4, h * 0.55, dz * lean * h * 0.4)
            tip = (dx * lean * h, h, dz * lean * h)
            quad(bm, [(-px, 0.0, -pz), (px, 0.0, pz), (mid[0] + px * 0.6, mid[1], mid[2] + pz * 0.6), (mid[0] - px * 0.6, mid[1], mid[2] - pz * 0.6)])
            quad(bm, [(mid[0] - px * 0.6, mid[1], mid[2] - pz * 0.6), (mid[0] + px * 0.6, mid[1], mid[2] + pz * 0.6), tip])
    return us.settle([sheet("Green", IVY, lambda bm: blades(bm, 22, 0.34)), sheet("Dry", WEED, lambda bm: blades(bm, 14, 0.28))])


def root():
    rng = random.Random(6)

    def roots(bm):
        for i in range(6):
            y0, x0 = rng.uniform(0.45, 0.85), rng.uniform(-0.12, 0.12)
            out, x1 = rng.uniform(0.15, 0.3), x0 + rng.uniform(-0.35, 0.35)
            path = []
            for k in range(14):
                t = k / 13
                arc = math.sin(t * math.pi * 0.5)
                path.append((x0 + (x1 - x0) * t + 0.02 * math.sin(k * 1.7 + i), y0 * (1 - t) ** 1.6 + 0.012,
                             -0.16 + out * arc))
            tube(bm, path, rng.uniform(0.012, 0.022), tip=0.25, sides=6)
    hole = sheet("Hole", HOLE, lambda bm: blob(bm, (0.0, 0.65), (0.16, 0.2), rng, -0.17))
    return us.settle([sheet("Roots", ROOT, roots), hole])


def moss_patch():
    rng = random.Random(2)
    parts = [sheet("MossBed", MOSS_DRY, lambda bm: blob(bm, (0.0, -0.02), (0.5, 0.1), rng, 0.002, facing=(0.0, 1.0, 0.0)))]
    for i in range(18):
        x, z = rng.uniform(-0.42, 0.42), rng.uniform(-0.09, 0.02)
        r = rng.uniform(0.03, 0.07) * (1.2 - abs(x))
        parts.append(us.ball(f"Moss{i}", r, (x, 0.0, z), MOSS if i % 3 else MOSS_DRY,
                             scale=(1.5, rng.uniform(0.3, 0.6), 1.2), segments=(8, 4)))
    return us.settle(parts)


MODELS = {
    "cobweb": cobweb, "cobweb_span": cobweb_span, "cobweb_drape": cobweb_drape, "mould_patch_a": mould_patch_a, "mould_patch_b": mould_patch_b,
    "mould_patch_c": mould_patch_c, "vine": vine, "weed_tuft": weed_tuft, "root": root, "moss_patch": moss_patch,
}
