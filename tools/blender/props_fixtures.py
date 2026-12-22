"""Bedroom and chapel pieces: a panelled bed, a nursery cot, a pew, a stone altar and a gilt picture frame.

Unity space, front towards +Z, back against the wall at -Z; `us.settle` puts each floor centre on the origin.
Art-role materials only. Kitchen, bath and hearth pieces live in props_service_fixtures.
"""
import furniture_parts as fp
import unity_space as us

WOOD = fp.WOOD
GILT = fp.GILT


def bed():
    parts = []
    for i, (x, z, height) in enumerate(((-0.755, -1.0, 1.0), (0.755, -1.0, 1.0), (-0.755, 1.0, 0.62), (0.755, 1.0, 0.62))):
        parts += [
            us.rod(f"Post{i}", 0.035, height - 0.06, (x, (height - 0.06) / 2, z), WOOD, segments=12),
            us.ball(f"Finial{i}", 0.04, (x, height - 0.03, z), WOOD, scale=(1.0, 1.3, 1.0), segments=(12, 6)),
            us.ring(f"Collar{i}", 0.04, 0.01, (x, height * 0.55, z), WOOD, segments=(12, 4)),
        ]
    parts += fp.panel("Head", (1.46, 0.62, 0.04), (0.0, 0.66, -1.0), frame=0.08)
    parts += fp.panel("Foot", (1.46, 0.32, 0.04), (0.0, 0.4, 1.0), frame=0.06)
    parts += [
        us.ball("HeadCrest", 0.2, (0.0, 0.97, -1.0), WOOD, scale=(2.2, 0.45, 0.2), segments=(18, 8)),
        us.box("RailL", (0.04, 0.18, 1.96), (-0.745, 0.3, 0.0), WOOD, bevel=0.008),
        us.box("RailR", (0.04, 0.18, 1.96), (0.745, 0.3, 0.0), WOOD, bevel=0.008),
        fp.cushion("Mattress", (1.44, 0.2, 1.94), (0.0, 0.47, 0.0), "linen", puff=0.25),
        us.box("Quilt", (1.54, 0.05, 1.3), (0.0, 0.59, 0.32), "fabric_floral", bevel=0.02),
        us.box("QuiltDropL", (0.03, 0.3, 1.3), (-0.775, 0.45, 0.32), "fabric_floral", bevel=0.01),
        us.box("QuiltDropR", (0.03, 0.3, 1.3), (0.775, 0.45, 0.32), "fabric_floral", bevel=0.01),
        us.rod("Bolster", 0.09, 1.4, (0.0, 0.64, -0.88), "linen", axis="x", segments=14),
        us.box("Turnback", (1.5, 0.04, 0.25), (0.0, 0.62, -0.3), "linen", bevel=0.015),
    ]
    parts += [fp.cushion(f"Pillow{i}", (0.6, 0.13, 0.36), (x, 0.66, -0.68), "linen", puff=0.4) for i, x in enumerate((-0.36, 0.36))]
    return us.settle(parts)


def crib():
    parts = []
    for i, (x, z) in enumerate(((-0.62, -0.32), (0.62, -0.32), (-0.62, 0.32), (0.62, 0.32))):
        parts += fp.turned_leg(f"Post{i}", x, z, 0.98, 0.022)
        parts.append(us.ball(f"Finial{i}", 0.03, (x, 1.0, z), WOOD, segments=(10, 6)))
    for i, side in enumerate((-1, 1)):
        parts.append(us.box(f"End{i}", (0.025, 0.55, 0.6), (side * 0.62, 0.62, 0.0), WOOD, bevel=0.004))
        parts.append(us.box(f"EndField{i}", (0.04, 0.42, 0.48), (side * 0.62, 0.62, 0.0), WOOD, bevel=0.01))
    parts += [
        fp.cushion("Mattress", (1.18, 0.1, 0.6), (0.0, 0.36, 0.0), "linen", puff=0.3),
        us.box("Blanket", (0.7, 0.04, 0.62), (0.18, 0.42, 0.0), "wool_herringbone", bevel=0.015),
        fp.cushion("Pillow", (0.3, 0.07, 0.4), (-0.42, 0.44, 0.0), "linen", puff=0.4),
    ]
    for side, z in (("F", 0.32), ("B", -0.32)):
        parts.append(us.box(f"Top{side}", (1.22, 0.045, 0.035), (0.0, 0.96, z), WOOD, bevel=0.01))
        parts.append(us.box(f"Low{side}", (1.22, 0.04, 0.03), (0.0, 0.3, z), WOOD))
        parts += [us.rod(f"Bar{side}{i}", 0.011, 0.64, (-0.5 + i * 0.1, 0.63, z), WOOD, segments=8) for i in range(11)]
        parts += [us.ball(f"Bead{side}{i}", 0.017, (-0.5 + i * 0.1, 0.63, z), WOOD, segments=(8, 5)) for i in range(11)]
    return us.settle(parts)


def pew():
    parts = [
        us.box("Seat", (2.26, 0.05, 0.42), (0.0, 0.45, 0.06), WOOD, bevel=0.012),
        us.box("SeatEdge", (2.26, 0.04, 0.03), (0.0, 0.43, 0.27), WOOD, bevel=0.01),
        us.box("Back", (2.26, 0.5, 0.04), (0.0, 0.73, -0.25), WOOD),
        us.box("BackRail", (2.3, 0.06, 0.07), (0.0, 0.99, -0.25), WOOD, bevel=0.015),
        us.box("BookLedge", (2.26, 0.02, 0.12), (0.0, 0.8, -0.31), WOOD),
        us.box("Kneeler", (2.2, 0.08, 0.14), (0.0, 0.1, 0.22), "fabric_velvet", bevel=0.02),
        us.box("Hymnal", (0.14, 0.03, 0.1), (-0.6, 0.825, -0.31), "leather", bevel=0.005),
    ]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.box(f"End{i}", (0.06, 0.88, 0.58), (side * 1.16, 0.44, 0.0), WOOD, bevel=0.01),
            us.ball(f"EndTop{i}", 0.29, (side * 1.16, 0.88, -0.02), WOOD, scale=(0.12, 0.35, 1.0), segments=(16, 8)),
            us.ball(f"Poppy{i}", 0.05, (side * 1.16, 1.0, -0.22), WOOD, scale=(1.0, 1.2, 1.0), segments=(10, 6)),
            us.box(f"Carving{i}", (0.07, 0.4, 0.3), (side * 1.16, 0.45, 0.02), WOOD, bevel=0.03),
        ]
    return us.settle(parts)


def altar():
    parts = [
        us.box("Base", (1.36, 0.88, 0.56), (0.0, 0.44, 0.0), "stone", bevel=0.01),
        us.box("Plinth", (1.5, 0.08, 0.66), (0.0, 0.04, 0.0), "stone", bevel=0.01),
        us.box("Mensa", (1.6, 0.08, 0.7), (0.0, 0.92, 0.0), "stone", bevel=0.015),
        us.box("Cloth", (1.62, 0.012, 0.72), (0.0, 0.966, 0.0), "linen", bevel=0.004),
        us.box("ClothFall", (1.62, 0.22, 0.012), (0.0, 0.86, 0.36), "linen", bevel=0.004),
        us.box("Frontal", (0.5, 0.6, 0.012), (0.0, 0.55, 0.29), "fabric_velvet", bevel=0.004),
        us.box("CrossV", (0.04, 0.3, 0.008), (0.0, 0.6, 0.298), GILT, bevel=0.002),
        us.box("CrossH", (0.18, 0.04, 0.008), (0.0, 0.66, 0.298), GILT, bevel=0.002),
    ]
    for i, x in enumerate((-0.48, 0.48)):
        parts += [
            us.box(f"Niche{i}", (0.24, 0.42, 0.03), (x, 0.42, 0.28), "stone", bevel=0.006),
            us.ball(f"Arch{i}", 0.12, (x, 0.63, 0.28), "stone", scale=(1.0, 0.7, 0.25), segments=(12, 6)),
            us.rod(f"Colonnette{i}", 0.025, 0.8, (x * 1.36, 0.46, 0.27), "stone", segments=10),
        ]
    return us.settle(parts)


def painting_frame():
    parts = [us.box("Canvas", (0.82, 0.62, 0.01), (0.0, 0.4, 0.0), "leather", bevel=0.0)]
    w, h = 1.0, 0.8
    for i, (size, x, y) in enumerate((((w, 0.09, 0.05), 0.0, h / 2 - 0.045), ((w, 0.09, 0.05), 0.0, -h / 2 + 0.045),
                                      ((0.09, h - 0.18, 0.05), w / 2 - 0.045, 0.0), ((0.09, h - 0.18, 0.05), -w / 2 + 0.045, 0.0))):
        parts.append(us.box(f"Rail{i}", size, (x, 0.4 + y, 0.01), GILT, bevel=0.012))
    for i, (x, y) in enumerate(((-0.45, 0.35), (0.45, 0.35), (-0.45, -0.35), (0.45, -0.35))):
        parts.append(us.ball(f"Corner{i}", 0.05, (x, 0.4 + y, 0.035), GILT, scale=(1.0, 1.0, 0.35), segments=(10, 6)))
    parts.append(us.ball("Cartouche", 0.07, (0.0, 0.8, 0.03), GILT, scale=(1.6, 0.8, 0.3), segments=(12, 6)))
    parts += [us.box(f"Bead{i}", size, (x, 0.4 + y, 0.02), GILT, bevel=0.004) for i, (size, x, y) in enumerate((
        ((0.84, 0.015, 0.02), 0.0, 0.315), ((0.84, 0.015, 0.02), 0.0, -0.315),
        ((0.015, 0.62, 0.02), 0.415, 0.0), ((0.015, 0.62, 0.02), -0.415, 0.0)))]
    return us.settle(parts)


MODELS = {"bed": bed, "crib": crib, "pew": pew, "altar": altar, "painting_frame": painting_frame}
