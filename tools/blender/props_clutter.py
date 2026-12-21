"""Small clutter without colliders: books, papers, candles, glass, crockery, toys, cobwebs.

Same conventions as props_furniture: Unity space, floor centre on the origin, front towards +Z.
No bevels, to stay under 1,500 triangles each (PropBudgetTests). Sizes match PropSizes in the game code.
"""
import math
import random

import bmesh
import bpy

import blender_common as bc
import unity_space as us

WOOD = "wood_dark"
IRON = "metal_old"
PAPER = "paper"
PORCELAIN = ("porcelain", (0.88, 0.86, 0.8))
WAX = ("wax", (0.86, 0.82, 0.68))
GLASS_GREEN = ("glass_green", (0.08, 0.2, 0.1))
GLASS_BROWN = ("glass_brown", (0.25, 0.12, 0.04))
BOOK_COLOURS = ("leather", ("book_green", (0.08, 0.16, 0.1)), ("book_red", (0.28, 0.06, 0.05)),
                ("book_blue", (0.06, 0.08, 0.18)), ("book_tan", (0.45, 0.35, 0.22)))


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


def book_stack():
    sizes = ((0.3, 0.045, 0.22), (0.27, 0.04, 0.2), (0.28, 0.05, 0.21), (0.24, 0.035, 0.18), (0.26, 0.04, 0.19), (0.22, 0.04, 0.17))
    parts, y = [], 0.0
    for i, (w, h, d) in enumerate(sizes):
        parts.append(flat(f"Book{i}", (w, h, d), (0.0, y + h / 2, 0.0), BOOK_COLOURS[i % len(BOOK_COLOURS)]))
        y += h
    return parts


def books_row():
    return book_row("Book", -0.3, 0.3, 0.0, 0.28, 0.2, random.Random(11))


def scattered_papers():
    sheets = ((-0.25, -0.195, True), (0.25, 0.195, True), (-0.295, 0.15, False), (0.295, -0.15, False),
              (0.0, 0.0, True), (-0.08, 0.1, False), (0.1, -0.08, True), (0.05, 0.16, False))
    parts = []
    for i, (x, z, wide) in enumerate(sheets):
        size = (0.297, 0.002, 0.21) if wide else (0.21, 0.002, 0.297)
        parts.append(flat(f"Sheet{i}", size, (x, 0.001 + i * 0.0024, z), PAPER))
    return parts


def candles():
    parts = [flat("Dish", (0.25, 0.01, 0.18), (0.0, 0.005, 0.0), IRON)]
    for i, (x, z, height) in enumerate(((-0.08, -0.03, 0.24), (0.02, 0.04, 0.18), (0.09, -0.02, 0.12))):
        parts.append(us.rod(f"Candle{i}", 0.025, height, (x, 0.01 + height / 2, z), WAX, segments=10))
    return parts


def candelabra():
    parts = [
        us.cone("Base", 0.06, 0.03, 0.03, (0.0, 0.015, 0.0), IRON, segments=12),
        us.rod("Stem", 0.012, 0.3, (0.0, 0.18, 0.0), IRON, segments=8),
        flat("Arm", (0.33, 0.02, 0.02), (0.0, 0.33, 0.0), IRON),
    ]
    for i, x in enumerate((-0.155, 0.0, 0.155)):
        parts.append(us.rod(f"Cup{i}", 0.02, 0.03, (x, 0.355, 0.0), IRON, segments=10))
        parts.append(us.rod(f"Candle{i}", 0.012, 0.13, (x, 0.435, 0.0), WAX, segments=8))
    return parts


def bottles():
    parts = []
    for i, (x, z, height, glass) in enumerate(((-0.115, -0.04, 0.24, GLASS_GREEN), (-0.035, 0.04, 0.32, GLASS_BROWN),
                                               (0.045, -0.04, 0.2, GLASS_GREEN), (0.115, 0.04, 0.27, GLASS_BROWN))):
        body = height * 0.68
        parts.append(us.rod(f"Body{i}", 0.035, body, (x, body / 2, z), glass, segments=12))
        parts.append(us.rod(f"Neck{i}", 0.012, height - body, (x, body + (height - body) / 2, z), glass, segments=8))
    return parts


def tea_set():
    return [
        flat("Tray", (0.45, 0.015, 0.3), (0.0, 0.0075, 0.0), IRON),
        us.ball("Pot", 0.07, (-0.08, 0.075, 0.0), PORCELAIN, scale=(1.0, 0.85, 1.0)),
        us.ball("Knob", 0.02, (-0.08, 0.16, 0.0), PORCELAIN),
        flat("Spout", (0.08, 0.02, 0.02), (0.0, 0.08, 0.0), PORCELAIN),
        us.rod("Cup0", 0.035, 0.05, (0.12, 0.04, -0.07), PORCELAIN, segments=12),
        us.rod("Cup1", 0.035, 0.05, (0.13, 0.04, 0.08), PORCELAIN, segments=12),
        us.cone("Bowl", 0.03, 0.045, 0.05, (-0.17, 0.04, 0.09), PORCELAIN, segments=12),
    ]


def plate_stack():
    return [us.rod(f"Plate{i}", 0.14, 0.012, (0.0, 0.006 + i * 0.015, 0.0), PORCELAIN, segments=20) for i in range(8)]


def fabric_rolls():
    rolls = ((0.9, 0.08, -0.145, ("cloth_red", (0.3, 0.05, 0.05))), (0.85, 0.08, 0.145, ("cloth_blue", (0.08, 0.1, 0.25))),
             (0.8, 0.22, 0.0, "fabric"))
    return [us.rod(f"Roll{i}", 0.08, length, (0.0, y, z), spec, axis="x", segments=14) for i, (length, y, z, spec) in enumerate(rolls)]


def toy_blocks():
    colours = (("toy_red", (0.6, 0.1, 0.08)), ("toy_blue", (0.1, 0.2, 0.55)), ("toy_yellow", (0.75, 0.6, 0.12)))
    spots = ((-0.19, 0.0375, -0.14), (0.19, 0.0375, 0.14), (-0.19, 0.0375, 0.14), (0.19, 0.0375, -0.14),
             (0.0, 0.0375, 0.0), (0.0, 0.1125, 0.0), (-0.07, 0.0375, 0.08), (0.08, 0.0375, -0.06))
    return [flat(f"Block{i}", (0.075, 0.075, 0.075), spot, colours[i % 3]) for i, spot in enumerate(spots)]


def cobweb():
    """Ribbons from a top corner (-x, top, -z) to the far ends of the two walls and down the corner."""
    corner = (-0.3, 0.6, -0.3)
    ends = [(0.3, 0.6, -0.3), (-0.3, 0.6, 0.3), (-0.3, 0.0, -0.3), (0.3, 0.3, -0.3), (-0.3, 0.3, 0.3), (0.0, 0.6, 0.3)]
    strands = [(corner, end) for end in ends]
    for fraction in (0.35, 0.7, 1.0):
        ring = [tuple(c + (e - c) * fraction for c, e in zip(corner, end)) for end in ends[:3]]
        strands += [(ring[0], ring[1]), (ring[1], ring[2]), (ring[2], ring[0])]
    bm = bmesh.new()
    normal = (1 / math.sqrt(3),) * 3
    for p, q in strands:
        d = [b - a for a, b in zip(p, q)]
        u = (d[1] * normal[2] - d[2] * normal[1], d[2] * normal[0] - d[0] * normal[2], d[0] * normal[1] - d[1] * normal[0])
        length = math.sqrt(sum(c * c for c in u)) or 1.0
        u = [c / length * 0.003 for c in u]
        for flip in (False, True):
            v = [bm.verts.new(us.point(*[a + s * b for a, b in zip(base, u)])) for base in (p, q) for s in (-1, 1)]
            bm.faces.new((v[2], v[3], v[1], v[0]) if flip else (v[0], v[1], v[3], v[2]))
    mesh = bpy.data.meshes.new("Web")
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(bc.material(("web", (0.72, 0.72, 0.7))))
    web = bpy.data.objects.new("Web", mesh)
    bpy.context.scene.collection.objects.link(web)
    return [web]


def broken_frame():
    gilt = ("gilt", (0.45, 0.33, 0.12))
    return [
        flat("Canvas", (0.6, 0.01, 0.45), (0.0, 0.005, 0.0), ("canvas", (0.2, 0.16, 0.12))),
        flat("Top", (0.7, 0.04, 0.06), (0.0, 0.02, -0.245), gilt),
        flat("Bottom", (0.5, 0.04, 0.06), (-0.1, 0.02, 0.245), gilt),
        flat("Left", (0.06, 0.04, 0.55), (-0.32, 0.02, 0.0), gilt),
        flat("Right", (0.06, 0.04, 0.4), (0.32, 0.02, -0.075), gilt),
        flat("Piece", (0.16, 0.04, 0.06), (0.27, 0.02, 0.245), gilt),
    ] + [flat(f"Shard{i}", (0.06, 0.005, 0.04), (x, 0.0475, z), ("glass", (0.5, 0.55, 0.58)))
         for i, (x, z) in enumerate(((-0.1, 0.05), (0.08, -0.1), (0.15, 0.12)))]


def letters():
    spots = ((-0.065, 0.0, -0.07, True), (0.065, 0.0, 0.07, True), (0.12, 0.0, -0.07, False), (-0.1, 0.0, 0.08, False))
    parts = [flat(f"Letter{i}", (0.22, 0.004, 0.11) if wide else (0.11, 0.004, 0.22), (x, 0.002 + i * 0.004, z), PAPER)
             for i, (x, _, z, wide) in enumerate(spots)]
    parts.append(flat("Bundle", (0.22, 0.03, 0.11), (-0.065, 0.015, -0.07), ("envelope", (0.78, 0.72, 0.6))))
    parts.append(flat("Ribbon", (0.02, 0.031, 0.112), (-0.065, 0.0155, -0.07), ("ribbon", (0.4, 0.05, 0.06))))
    return parts


def jars():
    glass = ("jar_glass", (0.45, 0.5, 0.42))
    parts = []
    for i, (x, z, radius, height) in enumerate(((-0.115, -0.04, 0.06, 0.2), (0.02, 0.05, 0.05, 0.25), (0.125, -0.03, 0.05, 0.15))):
        parts.append(us.rod(f"Jar{i}", radius, height - 0.02, (x, (height - 0.02) / 2, z), glass, segments=14))
        parts.append(us.rod(f"Lid{i}", radius * 0.9, 0.02, (x, height - 0.01, z), IRON, segments=14))
    return parts


MODELS = {
    "book_stack": book_stack, "books_row": books_row, "scattered_papers": scattered_papers, "candles": candles,
    "candelabra": candelabra, "bottles": bottles, "tea_set": tea_set, "plate_stack": plate_stack,
    "fabric_rolls": fabric_rolls, "toy_blocks": toy_blocks, "cobweb": cobweb, "broken_frame": broken_frame,
    "letters": letters, "jars": jars,
}
