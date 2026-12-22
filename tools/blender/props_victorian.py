"""Victorian furniture with colliders: wingback, piano, bookcase, cheval mirror, hall stand, pedestal, dead palm.

Unity space, front towards +Z, back against the wall at -Z; `us.settle` puts each floor centre on the origin.
Art-role materials only, except mirror glass.
"""
import math
import random

import furniture_parts as fp
import unity_space as us
from props_clutter import book_row

WOOD = fp.WOOD
GILT = fp.GILT
IRON = fp.IRON
MIRROR = ("mirror_glass", (0.5, 0.55, 0.58))
VELVET = "fabric_velvet"


def wingback_chair():
    parts = fp.turned_leg("LegFL", -0.3, 0.3, 0.14, 0.03) + fp.turned_leg("LegFR", 0.3, 0.3, 0.14, 0.03)
    parts += [us.box(f"LegB{i}", (0.05, 0.14, 0.05), (x, 0.07, -0.3), WOOD) for i, x in enumerate((-0.3, 0.3))]
    parts += [
        us.box("Base", (0.72, 0.2, 0.72), (0.0, 0.23, 0.0), VELVET, bevel=0.03),
        us.box("Skirt", (0.74, 0.04, 0.74), (0.0, 0.15, 0.0), WOOD, bevel=0.01),
        fp.cushion("Cushion", (0.56, 0.12, 0.58), (0.0, 0.39, 0.06), VELVET),
        us.tilted_box("Back", (0.66, 0.78, 0.14), (0.0, 0.76, -0.3), VELVET, pitch=-0.12),
        us.ball("Crest", 0.33, (0.0, 1.12, -0.33), VELVET, scale=(1.0, 0.25, 0.22), segments=(18, 8)),
    ]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.box(f"Arm{i}", (0.09, 0.22, 0.6), (side * 0.33, 0.44, 0.04), VELVET, bevel=0.03),
            us.rod(f"Roll{i}", 0.06, 0.62, (side * 0.35, 0.56, 0.04), VELVET, axis="z", segments=14),
            us.ring(f"Scroll{i}", 0.05, 0.012, (side * 0.35, 0.56, 0.35), VELVET, axis="z", segments=(14, 5)),
            us.tilted_box(f"Wing{i}", (0.08, 0.5, 0.34), (side * 0.36, 0.88, -0.17), VELVET, pitch=-0.1),
        ]
    parts += [fp.knob(f"Button{i}", (x, y, -0.22 + (y - 0.76) * 0.12), "leather", 0.012)
              for i, (x, y) in enumerate((x, y) for y in (0.62, 0.8, 0.98) for x in (-0.18, 0.0, 0.18))]
    parts += [fp.knob(f"Nail{i}", (-0.34 + i * 0.0425, 0.15, 0.375), GILT, 0.007) for i in range(17)]
    return us.settle(parts)


def piano_keys(z):
    parts = [us.box(f"White{i}", (0.0215, 0.022, 0.14), (-0.56 + i * 0.0225, 0.79, z), "porcelain", bevel=0.0) for i in range(50)]
    for i in range(49):
        if i % 7 not in (2, 6):
            parts.append(us.box(f"Black{i}", (0.012, 0.016, 0.085), (-0.549 + i * 0.0225, 0.805, z - 0.028), WOOD, bevel=0.0))
    return parts


def upright_piano():
    parts = [
        us.box("Case", (1.46, 1.22, 0.36), (0.0, 0.67, -0.12), WOOD, bevel=0.01),
        us.box("Lid", (1.5, 0.04, 0.42), (0.0, 1.3, -0.1), WOOD, bevel=0.012),
        us.box("Plinth", (1.46, 0.1, 0.4), (0.0, 0.05, -0.1), WOOD, bevel=0.01),
        us.box("Keybed", (1.4, 0.06, 0.26), (0.0, 0.75, 0.15), WOOD, bevel=0.008),
        us.box("Cheek", (1.46, 0.08, 0.06), (0.0, 0.84, 0.03), WOOD, bevel=0.01),
        us.tilted_box("Fall", (1.16, 0.1, 0.03), (0.0, 0.87, 0.06), WOOD, pitch=-0.5),
        us.box("Desk", (0.9, 0.1, 0.03), (0.0, 1.0, 0.075), WOOD, bevel=0.008),
    ]
    parts += piano_keys(0.2)
    parts += fp.panel("Upper", (1.1, 0.34, 0.02), (0.0, 1.1, 0.06), "fabric_jacquard", frame=0.06)
    parts += fp.panel("Lower", (1.2, 0.48, 0.02), (0.0, 0.38, 0.06))
    for i, side in enumerate((-1, 1)):
        parts += fp.turned_leg(f"Toe{i}", side * 0.63, 0.25, 0.72, 0.03)
        parts += [
            us.box(f"Bracket{i}", (0.06, 0.12, 0.3), (side * 0.63, 0.75, 0.13), WOOD, bevel=0.015),
            us.rolled_box(f"SconceArm{i}", (0.16, 0.012, 0.012), (side * 0.6, 1.05, 0.11), GILT, roll=side * 0.5),
            us.rod(f"SconceCup{i}", 0.02, 0.03, (side * 0.66, 1.1, 0.12), GILT, segments=10),
            us.rod(f"Candle{i}", 0.01, 0.09, (side * 0.66, 1.16, 0.12), "porcelain", segments=8),
            us.box(f"Pedal{i}", (0.03, 0.012, 0.08), (side * 0.06, 0.07, 0.12), GILT, bevel=0.004),
        ]
    return us.settle(parts)


def bookcase():
    rng = random.Random(5)
    parts = [us.box(f"End{i}", (0.04, 1.9, 0.4), (x, 0.97, 0.0), WOOD) for i, x in enumerate((-0.56, 0.56))]
    parts += [
        us.box("Back", (1.1, 1.9, 0.02), (0.0, 0.97, -0.19), WOOD),
        us.box("Plinth", (1.2, 0.1, 0.42), (0.0, 0.05, 0.0), WOOD, bevel=0.01),
        us.box("Waist", (1.18, 0.04, 0.42), (0.0, 0.62, 0.0), WOOD, bevel=0.01),
        us.box("Frieze", (1.16, 0.08, 0.4), (0.0, 1.9, 0.0), WOOD),
    ]
    parts += fp.moulding("Cornice", 1.2, (0.0, 1.96, 0.02), height=0.05, depth=0.42)
    for i, x in enumerate((-0.27, 0.27)):
        parts += fp.panel(f"Door{i}", (0.52, 0.48, 0.02), (x, 0.36, 0.19), frame=0.06)
        parts.append(fp.knob(f"Knob{i}", (x - (0.21 if x > 0 else -0.21), 0.4, 0.215)))
    for i, floor in enumerate((0.64, 1.06, 1.48)):
        parts.append(us.box(f"Shelf{i}", (1.1, 0.025, 0.37), (0.0, floor - 0.0125, 0.0), WOOD))
        parts += book_row(f"Row{i}_", -0.54, 0.54, floor, 0.36, 0.24, rng, z=-0.04)
    return us.settle(parts)


def standing_mirror():
    parts = [
        us.box("Frame", (0.5, 1.2, 0.04), (0.0, 1.12, 0.0), WOOD, bevel=0.012),
        us.box("Glass", (0.43, 1.12, 0.008), (0.0, 1.12, 0.022), MIRROR, bevel=0.0),
        us.ball("Crest", 0.08, (0.0, 1.74, 0.0), WOOD, scale=(1.6, 0.7, 0.3), segments=(14, 6)),
        us.rod("Stretcher", 0.014, 0.64, (0.0, 0.2, 0.0), WOOD, axis="x", segments=8),
    ]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.box(f"Foot{i}", (0.05, 0.05, 0.46), (side * 0.33, 0.04, 0.0), WOOD, bevel=0.015),
            us.rod(f"Post{i}", 0.02, 1.5, (side * 0.33, 0.8, 0.0), WOOD, segments=10),
            us.ball(f"Knop{i}", 0.03, (side * 0.33, 0.45, 0.0), WOOD, scale=(1.0, 1.4, 1.0), segments=(10, 6)),
            us.ball(f"Finial{i}", 0.03, (side * 0.33, 1.58, 0.0), WOOD, segments=(10, 6)),
            us.rod(f"Pivot{i}", 0.018, 0.06, (side * 0.28, 1.2, 0.0), GILT, axis="x", segments=10),
        ]
    return us.settle(parts)


def coat_rack():
    parts = [
        us.rod("Pole", 0.026, 1.6, (0.0, 0.92, 0.0), WOOD, segments=12),
        us.ball("Knop", 0.045, (0.0, 0.35, 0.0), WOOD, scale=(1.0, 1.5, 1.0), segments=(12, 6)),
        us.ball("Crown", 0.05, (0.0, 1.76, 0.0), WOOD, scale=(1.0, 0.8, 1.0), segments=(12, 6)),
        us.ball("Finial", 0.03, (0.0, 1.83, 0.0), WOOD, segments=(10, 6)),
        us.ball("Hat", 0.1, (0.13, 1.69, 0.0), "leather", scale=(1.0, 0.75, 1.1), segments=(14, 8)),
        us.ring("Brim", 0.12, 0.012, (0.13, 1.64, 0.0), "leather", segments=(18, 5)),
        us.ball("Shoulders", 0.17, (0.0, 1.55, 0.1), "wool_herringbone", scale=(1.0, 0.35, 0.45), segments=(14, 8)),
        us.cone("Body", 0.19, 0.14, 0.8, (0.0, 1.14, 0.12), "wool_herringbone", segments=14),
        us.rod("SleeveL", 0.04, 0.6, (-0.15, 1.25, 0.15), "wool_herringbone", segments=8),
        us.rod("SleeveR", 0.04, 0.6, (0.15, 1.25, 0.15), "wool_herringbone", segments=8),
        us.rod("Scarf", 0.025, 0.7, (-0.08, 1.25, 0.27), "fabric_floral", segments=8),
    ]
    for i in range(3):
        angle = math.tau * i / 3
        s, c = math.sin(angle), math.cos(angle)
        parts.append(us.rolled_box(f"Foot{i}", (0.04, 0.05, 0.24), (s * 0.12, 0.05, c * 0.12), WOOD, yaw=-angle))
        parts.append(us.ball(f"Toe{i}", 0.025, (s * 0.24, 0.02, c * 0.24), WOOD, segments=(8, 5)))
    for i in range(6):
        angle = math.tau * i / 6
        s, c = math.sin(angle), math.cos(angle)
        parts.append(us.rolled_box(f"Hook{i}", (0.012, 0.012, 0.16), (s * 0.08, 1.7, c * 0.08), GILT, yaw=-angle))
        parts.append(us.ball(f"HookTip{i}", 0.014, (s * 0.16, 1.73, c * 0.16), GILT, segments=(8, 5)))
    return us.settle(parts)


def pedestal():
    parts = [
        us.box("Plinth", (0.36, 0.08, 0.36), (0.0, 0.04, 0.0), WOOD, bevel=0.012),
        us.box("Step", (0.3, 0.05, 0.3), (0.0, 0.105, 0.0), WOOD, bevel=0.01),
        us.box("Cap", (0.34, 0.04, 0.34), (0.0, 1.08, 0.0), WOOD, bevel=0.012),
        us.box("Abacus", (0.28, 0.04, 0.28), (0.0, 1.04, 0.0), WOOD, bevel=0.01),
        us.cone("Shaft", 0.1, 0.085, 0.86, (0.0, 0.56, 0.0), WOOD, segments=16),
        us.ring("Torus", 0.1, 0.016, (0.0, 0.14, 0.0), WOOD, segments=(18, 6)),
        us.ring("Astragal", 0.088, 0.012, (0.0, 0.98, 0.0), GILT, segments=(18, 5)),
    ]
    parts += [us.box(f"Flute{i}", (0.012, 0.7, 0.012), (math.sin(a) * 0.093, 0.56, math.cos(a) * 0.093), WOOD, bevel=0.004)
              for i, a in enumerate(math.tau * k / 12 for k in range(12))]
    return us.settle(parts)


def frond(name, angle, reach, rise, droop, base):
    """An arching palm frond: a strap of short pitched segments with a V of drooping leaflets along it."""
    parts, steps = [], 9
    s, c = math.sin(angle), math.cos(angle)
    points = [(reach * k / steps, base + rise * math.sin(k / steps * 2.2) - droop * (k / steps) ** 2) for k in range(steps + 1)]
    for k in range(steps):
        (r0, y0), (r1, y1) = points[k], points[k + 1]
        r, y, length = (r0 + r1) / 2, (y0 + y1) / 2, math.hypot(r1 - r0, y1 - y0)
        pitch = -math.atan2(y1 - y0, r1 - r0)
        t = k / steps
        parts.append(us.turned_box(f"{name}Rib{k}", (0.012, 0.006, length * 1.05), (s * r, y, c * r), "leather", pitch=pitch, yaw=-angle, bevel=0.0))
        leaf = 0.2 * (1.0 - 0.6 * t)
        for j, side in enumerate((-1, 1)):
            turn = angle + side * 0.95
            hang = 0.55 + 0.4 * t
            reach_out = math.cos(hang) * leaf / 2
            center = (s * r + math.sin(turn) * reach_out, y - math.sin(hang) * leaf / 2, c * r + math.cos(turn) * reach_out)
            parts.append(us.turned_box(f"{name}Leaf{k}{j}", (0.018, 0.003, leaf), center, "leather", pitch=hang, yaw=-turn, bevel=0.0))
    return parts


def potted_palm():
    parts = [
        us.box("Stand", (0.42, 0.04, 0.42), (0.0, 0.32, 0.0), WOOD, bevel=0.01),
        us.cone("Jardiniere", 0.14, 0.2, 0.32, (0.0, 0.5, 0.0), "porcelain", segments=20),
        us.ring("Lip", 0.2, 0.015, (0.0, 0.66, 0.0), "porcelain", segments=(22, 5)),
        us.ball("Soil", 0.19, (0.0, 0.64, 0.0), "carpet_dirty", scale=(1.0, 0.1, 1.0), segments=(14, 5)),
        us.cone("Trunk", 0.04, 0.025, 0.4, (0.0, 0.85, 0.0), "leather", segments=10),
    ]
    parts += [us.rod(f"StandLeg{i}", 0.018, 0.3, (sx * 0.17, 0.15, sz * 0.17), WOOD, segments=8)
              for i, (sx, sz) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1)))]
    for f in range(7):
        parts += frond(f"Frond{f}", math.tau * f / 7 + 0.3, 0.3 + 0.06 * (f % 3), 0.35 + 0.1 * (f % 2), 0.5 + 0.15 * (f % 3), 1.0)
    return us.settle(parts)


MODELS = {
    "wingback_chair": wingback_chair, "upright_piano": upright_piano, "bookcase": bookcase,
    "standing_mirror": standing_mirror, "coat_rack": coat_rack, "pedestal": pedestal, "potted_palm": potted_palm,
}
