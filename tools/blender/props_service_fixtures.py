"""Kitchen, bath and hearth fixtures: a cast-iron range, the kitchen counter, a roll-top bath and a fireplace.

Unity space, front towards +Z, back against the wall at -Z; `us.settle` puts each floor centre on the origin.
Art-role materials only. The kitchen counter is a frame around the kitchen's six drawers (x +-1.8 m, 0.8-1.0 m
high), so its outline must not change.
"""
import furniture_parts as fp
import unity_space as us

WOOD = fp.WOOD
GILT = fp.GILT
IRON = fp.IRON


def stove():
    parts = [us.box(f"Foot{i}", (0.07, 0.06, 0.07), (x, 0.03, z), IRON, bevel=0.015)
             for i, (x, z) in enumerate(((-0.35, -0.25), (0.35, -0.25), (-0.35, 0.25), (0.35, 0.25)))]
    parts += [
        us.box("Body", (0.78, 0.74, 0.58), (0.0, 0.43, -0.02), IRON, bevel=0.012),
        us.box("Hob", (0.8, 0.04, 0.62), (0.0, 0.82, 0.0), IRON, bevel=0.01),
        us.box("Plinth", (0.8, 0.06, 0.6), (0.0, 0.09, 0.0), IRON, bevel=0.01),
        us.box("Oven", (0.36, 0.36, 0.025), (-0.17, 0.42, 0.28), IRON, bevel=0.01),
        us.box("Firebox", (0.26, 0.24, 0.025), (0.22, 0.5, 0.28), IRON, bevel=0.01),
        us.box("AshDoor", (0.26, 0.12, 0.025), (0.22, 0.22, 0.28), IRON, bevel=0.008),
        us.rod("Rail", 0.012, 0.78, (0.0, 0.72, 0.33), GILT, axis="x", segments=8),
        us.rod("OvenHandle", 0.01, 0.16, (-0.17, 0.56, 0.305), GILT, axis="x", segments=8),
        us.ball("Kettle", 0.09, (0.2, 0.92, -0.02), IRON, scale=(1.0, 0.8, 1.0), segments=(14, 8)),
        us.ring("KettleBail", 0.07, 0.006, (0.2, 0.98, -0.02), IRON, axis="x", segments=(14, 4)),
        us.rolled_box("Spout", (0.1, 0.02, 0.02), (0.29, 0.93, -0.02), IRON, roll=0.6),
    ]
    parts += [us.ring(f"Plate{i}", 0.1, 0.012, (x, 0.845, -0.05), IRON, segments=(20, 5)) for i, x in enumerate((-0.2, 0.2))]
    parts += [us.box(f"Vent{i}", (0.18, 0.01, 0.006), (0.22, 0.44 + i * 0.03, 0.295), IRON, bevel=0.0) for i in range(4)]
    parts += [us.ball(f"Rivet{i}", 0.008, (x, y, 0.27), GILT, segments=(6, 4))
              for i, (x, y) in enumerate((x, y) for x in (-0.37, 0.37) for y in (0.2, 0.45, 0.7))]
    return us.settle(parts)


def kitchen_counter():
    parts = [
        us.box("Base", (3.6, 0.74, 0.48), (0.0, 0.43, -0.02), WOOD),
        us.box("Plinth", (3.6, 0.06, 0.5), (0.0, 0.03, -0.01), WOOD, bevel=0.008),
        us.box("Rail", (3.6, 0.04, 0.5), (0.0, 0.78, -0.01), WOOD, bevel=0.008),
        us.box("EndL", (0.04, 1.0, 0.5), (-1.82, 0.5, -0.01), WOOD, bevel=0.006),
        us.box("EndR", (0.04, 1.0, 0.5), (1.82, 0.5, -0.01), WOOD, bevel=0.006),
        us.box("Top", (3.68, 0.04, 0.52), (0.0, 1.02, 0.0), "stone", bevel=0.01),
    ]
    for i in range(6):
        x = -1.5 + i * 0.6
        parts += fp.panel(f"Door{i}", (0.54, 0.62, 0.012), (x, 0.42, 0.226), frame=0.06)
        parts.append(us.ring(f"Pull{i}", 0.018, 0.005, (x + (0.2 if i % 2 else -0.2), 0.6, 0.25), GILT, axis="z", segments=(12, 4)))
    return us.settle(parts)


def bathtub():
    rings = ((0.6, 0.23, 0.12), (0.72, 0.3, 0.26), (0.8, 0.36, 0.46), (0.845, 0.39, 0.56), (0.85, 0.395, 0.6),
             (0.79, 0.335, 0.605), (0.75, 0.3, 0.46), (0.64, 0.22, 0.2))
    parts = [fp.loft("Tub", rings, (0.0, 0.0, 0.0), "porcelain", power=3.0)]
    for i, (x, z) in enumerate(((-0.58, -0.2), (0.58, -0.2), (-0.58, 0.2), (0.58, 0.2))):
        parts += [
            us.ball(f"Claw{i}", 0.05, (x * 1.05, 0.04, z * 1.15), IRON, scale=(1.0, 0.8, 1.0), segments=(10, 6)),
            us.cone(f"Leg{i}", 0.04, 0.06, 0.1, (x, 0.1, z), IRON, segments=10),
        ]
    parts += [
        us.rod("TapStem", 0.016, 0.16, (-0.8, 0.68, 0.0), GILT, segments=10),
        us.rolled_box("Spout", (0.12, 0.025, 0.025), (-0.75, 0.75, 0.0), GILT, roll=-0.4),
        us.ring("TapWheelL", 0.025, 0.006, (-0.8, 0.77, -0.06), GILT, segments=(12, 4)),
        us.ring("TapWheelR", 0.025, 0.006, (-0.8, 0.77, 0.06), GILT, segments=(12, 4)),
        us.ball("Plug", 0.02, (-0.6, 0.21, 0.0), IRON, scale=(1.0, 0.3, 1.0), segments=(8, 4)),
        us.rod("Chain", 0.003, 0.36, (-0.62, 0.4, 0.05), IRON, segments=4),
    ]
    return us.settle(parts)


def fireplace():
    parts = [
        us.box("Hearth", (1.6, 0.05, 0.5), (0.0, 0.025, 0.0), "stone", bevel=0.01),
        us.box("Insert", (0.84, 0.86, 0.04), (0.0, 0.48, -0.2), IRON, bevel=0.01),
        us.ball("ArchTop", 0.3, (0.0, 0.78, -0.18), IRON, scale=(1.1, 0.45, 0.05), segments=(16, 8)),
        us.box("Opening", (0.52, 0.5, 0.02), (0.0, 0.33, -0.17), "stone", bevel=0.0),
        us.box("Mantel", (1.6, 0.06, 0.34), (0.0, 1.2, -0.05), WOOD, bevel=0.015),
        us.box("Frieze", (1.4, 0.16, 0.24), (0.0, 1.09, -0.1), "stone", bevel=0.01),
        us.box("Shelf", (1.5, 0.05, 0.28), (0.0, 1.27, -0.08), WOOD, bevel=0.012),
        us.box("Grate", (0.44, 0.12, 0.2), (0.0, 0.16, -0.08), IRON, bevel=0.01),
        us.rod("Fender", 0.014, 1.0, (0.0, 0.09, 0.2), GILT, axis="x", segments=8),
    ]
    parts += fp.moulding("MantelBead", 1.56, (0.0, 1.16, 0.1), depth=0.04)
    for i, side in enumerate((-1, 1)):
        x = side * 0.62
        parts += [
            us.box(f"Jamb{i}", (0.3, 1.0, 0.32), (x, 0.55, -0.08), "stone", bevel=0.012),
            us.box(f"JambPanel{i}", (0.2, 0.7, 0.02), (x, 0.55, 0.085), "stone", bevel=0.01),
            us.box(f"Tiles{i}", (0.14, 0.7, 0.02), (side * 0.36, 0.48, -0.17), "floor_tiles", bevel=0.004),
            us.ball(f"Corbel{i}", 0.08, (x, 1.08, 0.05), "stone", scale=(1.0, 1.2, 0.8), segments=(10, 6)),
            us.rod(f"FenderPost{i}", 0.02, 0.08, (side * 0.5, 0.09, 0.2), GILT, segments=8),
        ]
    parts += [us.ball(f"Coal{i}", 0.04, (x, 0.25, z), "stone", segments=(8, 5))
              for i, (x, z) in enumerate(((-0.12, -0.1), (0.0, -0.06), (0.12, -0.1), (-0.06, -0.12), (0.07, -0.13)))]
    return us.settle(parts)


MODELS = {"stove": stove, "kitchen_counter": kitchen_counter, "bathtub": bathtub, "fireplace": fireplace}
