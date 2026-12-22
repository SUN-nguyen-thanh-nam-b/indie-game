"""Small clutter without colliders: books, papers, candles, bottles, crockery, cloth bolts, toys, a broken frame.

Unity space, floor centre on the origin, front towards +Z; `us.settle` keeps each prop on the floor.
Art-role materials, except bottle glass and the broken frame's shards. Few bevels, to stay under 1,500 triangles
each (PropBudgetTests).
"""
import math
import random

import unity_space as us

WOOD = "wood_dark"
IRON = "metal_old"
GILT = "brass"
PAPER = "paper"
WAX = "porcelain"
GLASS_GREEN = ("glass_green", (0.08, 0.2, 0.1))
GLASS_BROWN = ("glass_brown", (0.25, 0.12, 0.04))
SHARD = ("mirror_glass", (0.5, 0.55, 0.58))
BOOK_COLOURS = ("leather", "leather", "leather", "fabric_velvet", "wool_herringbone", "fabric_jacquard")


def flat(name, size, center, spec):
    return us.box(name, size, center, spec, bevel=0.0)


def book_row(name, x_from, x_to, floor, tallest, deepest, rng, z=0.0):
    """Books standing side by side from x_from to x_to; the first is the tallest and deepest."""
    parts, x = [], x_from
    while x < x_to - 0.02:
        width = min(rng.uniform(0.025, 0.055), x_to - x)
        height = tallest if not parts else tallest * rng.uniform(0.72, 0.97)
        depth = deepest if not parts else deepest * rng.uniform(0.75, 1.0)
        parts.append(flat(f"{name}{len(parts)}", (width * 0.96, height, depth), (x + width / 2, floor + height / 2, z), rng.choice(BOOK_COLOURS)))
        x += width
    return parts


def book(name, size, center, cover, yaw=0.0):
    """A closed book lying flat: boards and spine in `cover`, the page block showing on three edges."""
    w, h, d = size
    x, y, z = center
    return [
        us.turned_box(f"{name}Cover", (w, h, d), center, cover, yaw=yaw, bevel=0.003),
        us.turned_box(f"{name}Pages", (w - 0.012, h * 0.7, d + 0.004), (x + 0.006 * math.cos(yaw), y, z - 0.006 * math.sin(yaw)), PAPER,
                      yaw=yaw, bevel=0.0),
    ]


def book_stack():
    sizes = ((0.3, 0.045, 0.22), (0.27, 0.04, 0.2), (0.28, 0.05, 0.21), (0.24, 0.035, 0.18), (0.26, 0.04, 0.19), (0.22, 0.04, 0.17))
    rng = random.Random(4)
    parts, y = [], 0.0
    for i, (w, h, d) in enumerate(sizes):
        parts += book(f"Book{i}", (w, h, d), (rng.uniform(-0.01, 0.01), y + h / 2, 0.0), BOOK_COLOURS[i % len(BOOK_COLOURS)], rng.uniform(-0.15, 0.15))
        y += h
    return us.settle(parts)


def books_row():
    parts = book_row("Book", -0.25, 0.25, 0.0, 0.26, 0.19, random.Random(11))
    for i, side in enumerate((-1, 1)):
        parts.append(us.box(f"End{i}", (0.012, 0.18, 0.12), (side * 0.27, 0.09, 0.0), GILT, bevel=0.003))
        parts.append(us.box(f"EndFoot{i}", (0.06, 0.01, 0.12), (side * 0.25, 0.005, 0.0), GILT, bevel=0.0))
    return us.settle(parts)


def scattered_papers():
    rng = random.Random(6)
    sheets = ((-0.25, -0.195, True), (0.25, 0.195, True), (-0.295, 0.15, False), (0.295, -0.15, False),
              (0.0, 0.0, True), (-0.08, 0.1, False), (0.1, -0.08, True), (0.05, 0.16, False))
    parts = []
    for i, (x, z, wide) in enumerate(sheets):
        size = (0.297, 0.002, 0.21) if wide else (0.21, 0.002, 0.297)
        parts.append(us.turned_box(f"Sheet{i}", size, (x, 0.004 + i * 0.003, z), PAPER, pitch=rng.uniform(-0.04, 0.04),
                                   yaw=rng.uniform(-0.3, 0.3), bevel=0.0))
    parts.append(us.ball("Crumple", 0.04, (0.3, 0.035, 0.22), PAPER, scale=(1.0, 0.8, 0.9), segments=(8, 6)))
    return us.settle(parts)


def taper(name, x, z, base, height, radius=0.011):
    return [
        us.rod(f"{name}Wax", radius, height, (x, base + height / 2, z), WAX, segments=8),
        us.ball(f"{name}Drip", radius * 0.6, (x + radius * 0.7, base + height * 0.8, z), WAX, scale=(1.0, 2.2, 1.0), segments=(6, 4)),
        us.rod(f"{name}Wick", 0.0015, 0.01, (x, base + height + 0.005, z), "leather", segments=4),
    ]


def candles():
    parts = [us.ball("Tray", 0.13, (0.0, 0.006, 0.0), IRON, scale=(1.0, 0.05, 0.7), segments=(18, 5)),
             us.ball("Pool", 0.08, (0.0, 0.012, 0.0), WAX, scale=(1.2, 0.08, 0.8), segments=(12, 4))]
    for i, (x, z, height) in enumerate(((-0.08, -0.03, 0.22), (0.02, 0.04, 0.16), (0.09, -0.02, 0.1))):
        parts.append(us.rod(f"Socket{i}", 0.018, 0.025, (x, 0.024, z), IRON, segments=10))
        parts += taper(f"Taper{i}", x, z, 0.036, height, radius=0.014)
    return us.settle(parts)


def candelabra():
    parts = [
        us.ball("Foot", 0.065, (0.0, 0.02, 0.0), GILT, scale=(1.0, 0.35, 1.0), segments=(14, 6)),
        us.cone("Stem", 0.014, 0.01, 0.26, (0.0, 0.17, 0.0), GILT, segments=10),
        us.ball("Knop", 0.022, (0.0, 0.14, 0.0), GILT, scale=(1.0, 1.3, 1.0), segments=(10, 6)),
        us.rolled_box("ArmL", (0.13, 0.012, 0.012), (-0.06, 0.29, 0.0), GILT, roll=-0.25),
        us.rolled_box("ArmR", (0.13, 0.012, 0.012), (0.06, 0.29, 0.0), GILT, roll=0.25),
        us.rod("CentreCup", 0.018, 0.03, (0.0, 0.33, 0.0), GILT, segments=10),
    ]
    parts += taper("Centre", 0.0, 0.0, 0.345, 0.13)
    for i, side in enumerate((-1, 1)):
        parts += [us.rod(f"Cup{i}", 0.018, 0.03, (side * 0.12, 0.315, 0.0), GILT, segments=10),
                  us.ball(f"Pan{i}", 0.03, (side * 0.12, 0.3, 0.0), GILT, scale=(1.0, 0.2, 1.0), segments=(10, 4))]
        parts += taper(f"Side{i}", side * 0.12, 0.0, 0.33, 0.09 + 0.03 * i)
    return us.settle(parts)


def bottles():
    parts = []
    for i, (x, z, height, glass) in enumerate(((-0.115, -0.04, 0.24, GLASS_GREEN), (-0.035, 0.04, 0.32, GLASS_BROWN),
                                               (0.045, -0.04, 0.2, GLASS_GREEN), (0.115, 0.04, 0.27, GLASS_BROWN))):
        body = height * 0.6
        parts += [
            us.rod(f"Body{i}", 0.035, body, (x, body / 2, z), glass, segments=12),
            us.ball(f"Shoulder{i}", 0.035, (x, body, z), glass, scale=(1.0, 0.6, 1.0), segments=(12, 5)),
            us.cone(f"Neck{i}", 0.014, 0.01, height - body - 0.03, (x, body + (height - body - 0.03) / 2 + 0.015, z), glass, segments=8),
            us.rod(f"Cork{i}", 0.009, 0.02, (x, height - 0.01, z), WOOD, segments=6),
            us.rod(f"Label{i}", 0.0365, body * 0.22, (x, body * 0.5, z), PAPER, segments=12),
        ]
    return us.settle(parts)


def plate_stack():
    parts = []
    for i in range(6):
        y = 0.006 + i * 0.015
        parts.append(us.cone(f"Plate{i}", 0.09, 0.14, 0.014, (0.003 * (i % 3), y, 0.0), WAX, segments=16))
        parts.append(us.ring(f"Rim{i}", 0.135, 0.004, (0.003 * (i % 3), y + 0.007, 0.0), WAX, segments=(16, 3)))
    parts += [us.cone("Cup", 0.03, 0.045, 0.055, (0.02, 0.125, 0.01), WAX, segments=14),
              us.ring("CupHandle", 0.018, 0.004, (0.07, 0.125, 0.01), WAX, axis="z", segments=(10, 3))]
    return us.settle(parts)


def fabric_rolls():
    rolls = ((0.9, 0.08, -0.145, "fabric_velvet"), (0.85, 0.08, 0.145, "fabric_floral"), (0.8, 0.22, 0.0, "fabric_jacquard"))
    parts = []
    for i, (length, y, z, spec) in enumerate(rolls):
        parts.append(us.rod(f"Roll{i}", 0.08, length, (0.0, y, z), spec, axis="x", segments=14))
        parts.append(us.rod(f"Core{i}", 0.02, length + 0.02, (0.0, y, z), PAPER, axis="x", segments=8))
    parts.append(us.box("Tail", (0.3, 0.004, 0.2), (0.3, 0.30, 0.0), "fabric_jacquard", bevel=0.0))
    return us.settle(parts)


def toy_blocks():
    papers = ("wall_paper", "fabric_floral", "wall_paper", WOOD)
    spots = ((-0.19, 0.0375, -0.14), (0.19, 0.0375, 0.14), (-0.19, 0.0375, 0.14), (0.19, 0.0375, -0.14),
             (0.0, 0.0375, 0.0), (0.0, 0.1125, 0.0), (-0.07, 0.0375, 0.08), (0.08, 0.0375, -0.06))
    rng = random.Random(2)
    return us.settle([us.turned_box(f"Block{i}", (0.075, 0.075, 0.075), spot, papers[i % len(papers)], yaw=rng.uniform(-0.5, 0.5), bevel=0.006)
                      for i, spot in enumerate(spots)])


def broken_frame():
    parts = [flat("Canvas", (0.6, 0.008, 0.45), (0.0, 0.004, 0.0), "leather")]
    pieces = (((0.7, 0.035, 0.06), (0.0, 0.02, -0.245), 0.0), ((0.46, 0.035, 0.06), (-0.12, 0.02, 0.245), 0.04),
              ((0.06, 0.035, 0.55), (-0.32, 0.02, 0.0), 0.0), ((0.06, 0.035, 0.38), (0.33, 0.02, -0.08), 0.08),
              ((0.16, 0.035, 0.06), (0.32, 0.02, 0.3), 0.6))
    parts += [us.turned_box(f"Rail{i}", size, center, GILT, yaw=yaw, bevel=0.004) for i, (size, center, yaw) in enumerate(pieces)]
    parts += [us.turned_box(f"Shard{i}", (0.07, 0.004, 0.045), (x, 0.04, z), SHARD, yaw=yaw, bevel=0.0)
              for i, (x, z, yaw) in enumerate(((-0.1, 0.05, 0.4), (0.08, -0.1, -0.7), (0.15, 0.12, 1.1), (-0.2, -0.12, 2.0)))]
    return us.settle(parts)


def letters():
    spots = ((-0.065, -0.07, True, 0.1), (0.065, 0.07, True, -0.2), (0.12, -0.07, False, 0.15), (-0.1, 0.08, False, -0.1))
    parts = [us.turned_box(f"Letter{i}", (0.22, 0.003, 0.11) if wide else (0.11, 0.003, 0.22), (x, 0.002 + i * 0.004, z), PAPER,
                           yaw=yaw, bevel=0.0) for i, (x, z, wide, yaw) in enumerate(spots)]
    parts += [
        us.box("Bundle", (0.22, 0.03, 0.11), (-0.065, 0.032, -0.07), PAPER, bevel=0.002),
        us.box("Ribbon", (0.02, 0.032, 0.114), (-0.065, 0.032, -0.07), "fabric_velvet", bevel=0.0),
        us.ball("Seal", 0.012, (0.065, 0.012, 0.07), "fabric_velvet", scale=(1.0, 0.3, 1.0), segments=(8, 4)),
    ]
    return us.settle(parts)


def jars():
    parts = []
    for i, (x, z, radius, height, spec) in enumerate(((-0.115, -0.04, 0.06, 0.2, "leather"), (0.02, 0.05, 0.05, 0.25, WAX),
                                                      (0.125, -0.03, 0.05, 0.15, "leather"))):
        parts += [
            us.cone(f"Jar{i}", radius * 0.85, radius, height - 0.03, (x, (height - 0.03) / 2, z), spec, segments=14),
            us.ball(f"Cover{i}", radius * 1.1, (x, height - 0.025, z), "linen", scale=(1.0, 0.35, 1.0), segments=(12, 5)),
            us.ring(f"String{i}", radius * 0.95, 0.003, (x, height - 0.035, z), "leather", segments=(14, 3)),
        ]
    return us.settle(parts)


MODELS = {
    "book_stack": book_stack, "books_row": books_row, "scattered_papers": scattered_papers, "candles": candles,
    "candelabra": candelabra, "bottles": bottles, "plate_stack": plate_stack, "fabric_rolls": fabric_rolls,
    "toy_blocks": toy_blocks, "broken_frame": broken_frame, "letters": letters, "jars": jars,
}
