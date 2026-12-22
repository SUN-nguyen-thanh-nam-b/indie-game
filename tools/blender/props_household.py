"""Household pieces: washstand, vanity, high-cistern water closet, rocking horse, dress form, ironing board,
pantry shelves and a stack of packing crates.

Unity space, front towards +Z, back against the wall at -Z; `us.settle` puts each floor centre on the origin.
Art-role materials only, except mirror glass.
"""
import math
import random

import furniture_parts as fp
import unity_space as us

WOOD = fp.WOOD
GILT = fp.GILT
IRON = fp.IRON
CHINA = "porcelain"
MIRROR = ("mirror_glass", (0.5, 0.55, 0.58))


def washstand():
    parts = fp.four_legs("Leg", 0.62, 0.4, 0.2, 0.025) + [
        us.box("Apron", (0.86, 0.1, 0.44), (0.0, 0.62, 0.0), WOOD),
        us.box("Drawer", (0.6, 0.07, 0.012), (0.0, 0.62, 0.225), WOOD, bevel=0.004),
        fp.knob("KnobL", (-0.15, 0.62, 0.235)), fp.knob("KnobR", (0.15, 0.62, 0.235)),
        us.box("Top", (0.9, 0.03, 0.48), (0.0, 0.685, 0.0), CHINA, bevel=0.01),
        us.box("Splash", (0.9, 0.24, 0.03), (0.0, 0.82, -0.225), CHINA, bevel=0.01),
        us.box("Shelf", (0.8, 0.02, 0.4), (0.0, 0.14, 0.0), WOOD),
        us.cone("Basin", 0.1, 0.2, 0.09, (0.08, 0.745, 0.02), CHINA, segments=22),
        us.ball("Ewer", 0.08, (-0.25, 0.8, 0.0), CHINA, scale=(1.0, 1.3, 1.0), segments=(16, 8)),
        us.cone("EwerNeck", 0.05, 0.065, 0.08, (-0.25, 0.9, 0.0), CHINA, segments=14),
        us.ring("EwerHandle", 0.05, 0.008, (-0.32, 0.84, 0.0), CHINA, axis="z", segments=(14, 4)),
        us.box("Towel", (0.04, 0.3, 0.3), (0.45, 0.55, 0.0), "linen", bevel=0.015),
        us.rod("TowelRail", 0.008, 0.36, (0.47, 0.7, 0.0), WOOD, axis="z", segments=8),
    ]
    return us.settle(parts)


def vanity():
    parts = fp.four_legs("Leg", 0.66, 0.5, 0.2, 0.024) + [
        us.box("Top", (1.1, 0.03, 0.48), (0.0, 0.685, 0.0), WOOD, bevel=0.01),
        us.box("Apron", (1.04, 0.1, 0.44), (0.0, 0.62, 0.0), WOOD),
        us.box("Glass", (0.6, 0.6, 0.008), (0.0, 1.08, -0.18), MIRROR, bevel=0.0),
        us.ring("GlassFrame", 0.33, 0.02, (0.0, 1.08, -0.18), WOOD, axis="z", segments=(32, 6)),
        us.ball("Crest", 0.06, (0.0, 1.44, -0.18), WOOD, scale=(1.8, 0.8, 0.4), segments=(12, 6)),
        us.box("Brush", (0.14, 0.03, 0.05), (0.28, 0.715, 0.08), "leather", bevel=0.01),
        us.ball("Jar", 0.035, (-0.3, 0.73, 0.05), CHINA, scale=(1.0, 1.2, 1.0), segments=(12, 6)),
    ]
    for i, side in enumerate((-1, 1)):
        parts += [
            us.rod(f"Stand{i}", 0.018, 0.52, (side * 0.38, 0.96, -0.18), WOOD, segments=10),
            us.ball(f"Finial{i}", 0.026, (side * 0.38, 1.24, -0.18), WOOD, segments=(10, 6)),
            us.box(f"Box{i}", (0.18, 0.12, 0.3), (side * 0.4, 0.76, -0.04), WOOD, bevel=0.008),
            fp.knob(f"BoxKnob{i}", (side * 0.4, 0.76, 0.115), radius=0.009),
        ]
    return us.settle(parts)


def toilet():
    parts = [
        us.cone("Pedestal", 0.15, 0.11, 0.3, (0.0, 0.15, 0.08), CHINA, segments=18),
        us.ball("Bowl", 0.2, (0.0, 0.33, 0.1), CHINA, scale=(0.95, 0.6, 1.2), segments=(20, 10)),
        us.ring("Seat", 0.16, 0.025, (0.0, 0.45, 0.1), WOOD, segments=(24, 6)),
        us.box("Lid", (0.36, 0.4, 0.025), (0.0, 0.64, -0.1), WOOD, bevel=0.01),
        us.box("Cistern", (0.46, 0.2, 0.2), (0.0, 0.88, -0.22), WOOD, bevel=0.012),
        us.rod("FlushPipe", 0.02, 0.4, (0.0, 0.58, -0.25), GILT, segments=10),
        us.rod("PullChain", 0.004, 0.32, (0.2, 0.62, -0.16), IRON, segments=4),
        us.ball("PullHandle", 0.016, (0.2, 0.45, -0.16), CHINA, scale=(1.0, 1.8, 1.0), segments=(8, 5)),
    ]
    parts += [us.box(f"Bracket{i}", (0.03, 0.1, 0.16), (x, 0.74, -0.24), IRON, bevel=0.006) for i, x in enumerate((-0.16, 0.16))]
    return us.settle(parts)


def rocker(name, z, length=1.1, rise=0.1):
    parts, steps = [], 8
    for k in range(steps):
        t0, t1 = k / steps - 0.5, (k + 1) / steps - 0.5
        y0, y1 = rise * (2 * t0) ** 2, rise * (2 * t1) ** 2
        roll = math.atan2(y1 - y0, (t1 - t0) * length)
        parts.append(us.rolled_box(f"{name}{k}", (length / steps * 1.08, 0.045, 0.03), ((t0 + t1) / 2 * length, (y0 + y1) / 2 + 0.025, z), WOOD, roll=roll))
    return parts


def rocking_horse():
    paint, hair = CHINA, "leather"
    parts = rocker("RockerL", -0.14) + rocker("RockerR", 0.14)
    parts += [us.rod(f"Tie{i}", 0.014, 0.3, (x, 0.04 + 0.1 * (2 * x / 1.1) ** 2, 0.0), WOOD, axis="z", segments=8) for i, x in enumerate((-0.3, 0.3))]
    for i, side in enumerate((-1, 1)):
        for j, (x, roll) in enumerate(((0.24, 0.3), (-0.22, -0.3))):
            parts.append(us.rolled_box(f"Leg{i}{j}", (0.045, 0.44, 0.045), (x + 0.06 * (1 if roll > 0 else -1), 0.3, side * 0.09), paint, roll=roll))
            parts.append(us.ball(f"Hoof{i}{j}", 0.03, (x + 0.12 * (1 if roll > 0 else -1), 0.1, side * 0.09), hair, segments=(8, 5)))
        parts.append(us.cone(f"Ear{i}", 0.025, 0.005, 0.07, (0.37, 1.0, side * 0.04), paint, segments=8))
        parts.append(us.ball(f"Eye{i}", 0.012, (0.47, 0.93, side * 0.07), hair, segments=(8, 4)))
        parts.append(us.ring(f"Stirrup{i}", 0.03, 0.005, (-0.02, 0.47, side * 0.16), GILT, axis="z", segments=(12, 4)))
    parts += [
        us.ball("Body", 0.28, (0.0, 0.6, 0.0), paint, scale=(1.2, 0.55, 0.5), segments=(18, 10)),
        us.ball("Neck", 0.14, (0.27, 0.78, 0.0), paint, scale=(0.75, 1.4, 0.7), segments=(14, 8)),
        us.ball("Head", 0.12, (0.42, 0.92, 0.0), paint, scale=(1.5, 0.75, 0.7), segments=(14, 8)),
        us.rolled_box("Mane", (0.26, 0.05, 0.03), (0.22, 0.87, 0.0), hair, roll=0.85),
        us.ball("Tail", 0.08, (-0.38, 0.55, 0.0), hair, scale=(0.8, 2.0, 0.6), segments=(10, 6)),
        us.box("Saddle", (0.26, 0.03, 0.3), (-0.02, 0.755, 0.0), "fabric_velvet", bevel=0.012),
        us.rolled_box("Rein", (0.32, 0.012, 0.012), (0.26, 0.83, 0.0), hair, roll=0.33),
    ]
    parts += [us.ball(f"Dapple{i}", 0.035, (x, y, side * 0.13), hair, scale=(1.0, 0.8, 0.15), segments=(8, 4))
              for i, (x, y, side) in enumerate(((-0.18, 0.62, 1), (0.05, 0.56, 1), (0.16, 0.64, 1), (-0.1, 0.58, -1), (0.12, 0.6, -1)))]
    return us.settle(parts)


def dress_form():
    parts = [
        us.rod("Pole", 0.016, 0.72, (0.0, 0.44, 0.0), WOOD, segments=10),
        us.ball("Knop", 0.03, (0.0, 0.3, 0.0), WOOD, scale=(1.0, 1.4, 1.0), segments=(10, 6)),
        us.ball("Hips", 0.2, (0.0, 0.92, 0.0), "linen", scale=(1.0, 0.75, 0.72), segments=(18, 10)),
        us.cone("Waist", 0.13, 0.15, 0.24, (0.0, 1.1, 0.0), "linen", segments=18),
        us.ball("Bust", 0.18, (0.0, 1.32, 0.02), "linen", scale=(1.0, 0.9, 0.75), segments=(18, 10)),
        us.ball("Shoulders", 0.19, (0.0, 1.45, 0.0), "linen", scale=(1.0, 0.35, 0.6), segments=(16, 8)),
        us.rod("Neck", 0.045, 0.09, (0.0, 1.53, 0.0), "linen", segments=12),
        us.ball("NeckCap", 0.035, (0.0, 1.59, 0.0), WOOD, scale=(1.0, 0.6, 1.0), segments=(10, 6)),
        us.ring("TapeMeasure", 0.16, 0.006, (0.0, 1.1, 0.0), "fabric_floral", segments=(20, 4)),
        us.box("Bodice", (0.34, 0.3, 0.02), (0.0, 1.25, 0.14), "fabric_velvet", bevel=0.008),
    ]
    for i in range(3):
        angle = math.tau * i / 3
        s, c = math.sin(angle), math.cos(angle)
        parts.append(us.rolled_box(f"Foot{i}", (0.035, 0.04, 0.22), (s * 0.1, 0.03, c * 0.1), WOOD, yaw=-angle))
    return us.settle(parts)


def ironing_board():
    parts = [
        us.box("Board", (1.3, 0.025, 0.34), (0.0, 0.83, 0.0), WOOD, bevel=0.008),
        us.box("Cover", (1.24, 0.012, 0.36), (0.0, 0.85, 0.0), "linen", bevel=0.005),
        us.box("Iron", (0.18, 0.06, 0.09), (0.35, 0.89, 0.0), IRON, bevel=0.015),
        us.ring("IronHandle", 0.04, 0.008, (0.35, 0.94, 0.0), IRON, axis="z", segments=(12, 4)),
        us.box("Folded", (0.3, 0.05, 0.25), (-0.4, 0.88, 0.0), "fabric_floral", bevel=0.015),
    ]
    for i, (z, lean) in enumerate(((-0.13, 0.55), (-0.13, -0.55), (0.13, 0.55), (0.13, -0.55))):
        parts.append(us.rolled_box(f"Leg{i}", (0.03, 0.95, 0.03), (0.0, 0.41, z), WOOD, roll=lean))
    parts += [us.box(f"Foot{i}", (0.04, 0.03, 0.36), (x, 0.015, 0.0), WOOD, bevel=0.008) for i, x in enumerate((-0.26, 0.26))]
    return us.settle(parts)


def shelf_unit():
    rng = random.Random(3)
    parts = [us.box(f"End{i}", (0.03, 1.8, 0.4), (x, 0.9, 0.0), WOOD) for i, x in enumerate((-0.485, 0.485))]
    parts += [us.box("Back", (0.94, 1.8, 0.015), (0.0, 0.9, -0.19), WOOD, bevel=0.0)]
    parts += fp.moulding("Cornice", 1.0, (0.0, 1.78, 0.01), depth=0.41)
    for i, y in enumerate((0.08, 0.5, 0.92, 1.34)):
        parts.append(us.box(f"Shelf{i}", (0.94, 0.025, 0.38), (0.0, y, 0.0), WOOD))
        parts.append(us.box(f"Lip{i}", (0.94, 0.04, 0.012), (0.0, y + 0.02, 0.19), WOOD, bevel=0.003))
        x = -0.4
        while x < 0.36:
            kind, width = rng.choice((("crock", 0.16), ("jar", 0.1), ("bundle", 0.22), ("gap", 0.12)))
            cx = x + width / 2
            if kind == "crock":
                parts.append(us.cone(f"Crock{i}{len(parts)}", 0.07, 0.06, 0.2, (cx, y + 0.11, 0.0), "stone", segments=14))
            elif kind == "jar":
                parts.append(us.rod(f"Jar{i}{len(parts)}", 0.04, 0.16, (cx, y + 0.09, 0.02), CHINA, segments=12))
                parts.append(us.rod(f"Cap{i}{len(parts)}", 0.042, 0.02, (cx, y + 0.18, 0.02), "linen", segments=12))
            elif kind == "bundle":
                parts.append(us.box(f"Bundle{i}{len(parts)}", (0.2, 0.1, 0.28), (cx, y + 0.06, 0.0), "linen", bevel=0.03))
            x += width + 0.02
    return us.settle(parts)


def crate(name, size, center, rng):
    w, h, d = size
    x, y, z = center
    parts = [us.box(f"{name}Box", (w - 0.02, h - 0.02, d - 0.02), center, WOOD, bevel=0.004)]
    for k, dy in enumerate((-h / 2 + 0.05, 0.0, h / 2 - 0.05)):
        parts.append(us.box(f"{name}Front{k}", (w, 0.07, 0.015), (x, y + dy, z + d / 2), WOOD, bevel=0.004))
        parts.append(us.box(f"{name}Side{k}", (0.015, 0.07, d), (x - w / 2, y + dy, z), WOOD, bevel=0.004))
    parts.append(us.box(f"{name}Stencil", (w * 0.4, 0.05, 0.002), (x + rng.uniform(-0.05, 0.05), y + 0.1, z + d / 2 + 0.009), "leather", bevel=0.0))
    return parts


def crate_stack():
    rng = random.Random(9)
    parts = crate("A", (0.5, 0.6, 0.7), (-0.25, 0.3, 0.0), rng) + crate("B", (0.5, 0.6, 0.7), (0.25, 0.3, 0.0), rng)
    parts += crate("C", (0.6, 0.55, 0.6), (0.05, 0.875, -0.05), rng)
    parts += [
        us.ring("Rope", 0.12, 0.015, (-0.25, 0.62, 0.1), "linen", segments=(16, 5)),
        us.box("Straw", (0.4, 0.04, 0.3), (0.06, 1.165, 0.0), "carpet_dirty", bevel=0.015),
    ]
    return us.settle(parts)


MODELS = {
    "washstand": washstand, "vanity": vanity, "toilet": toilet, "rocking_horse": rocking_horse,
    "dress_form": dress_form, "ironing_board": ironing_board, "shelf_unit": shelf_unit, "crate_stack": crate_stack,
}
