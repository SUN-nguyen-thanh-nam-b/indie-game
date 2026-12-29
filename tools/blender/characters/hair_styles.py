"""Hair built from locks of the shared strand map, whole or cut down to what shows under a hat."""
import math

import bmesh
from mathutils import Vector, noise

import garment_mesh as gm
from hair_cards import Cards
from hair_scalp import Scalp
from hair_textures import BAND, DENSE, SCALP, SCALP_LENGTH, UNDER, WISPY

COLUMNS, TURNS = 48, 4
HAIRLINE = ((0, 0.043), (35, 0.052), (48, 0.070), (58, 0.096), (69, 0.117), (80, 0.108), (92, 0.104), (102, 0.110), (109, 0.134), (118, 0.156), (138, 0.174), (180, 0.178))
# tie: metres under the crown at the back; parting: angle and metres under the crown; fall: the tail's bends from the tie (left, back, down)
STYLES = {"ponytail01": {
    "tie": 0.082, "tie_hat": 0.150, "parting": (14, 0.012), "parting_hat": (14, 0.046),
    "fall": ((0, 0, 0), (0.002, 0.046, 0.004), (0.014, 0.080, -0.060), (0.034, 0.076, -0.150), (0.044, 0.058, -0.270)),
    "fall_hat": ((0, 0, 0), (0.002, 0.050, 0.006), (0.014, 0.112, 0.000), (0.034, 0.102, -0.100), (0.044, 0.078, -0.230)),
}}


def hair(person, style, material, skull, hat=False):
    shape = STYLES[style]
    cards, scalp = Cards(person), Scalp(person, skull, hat)
    tie = scalp.toward(180, shape["tie_hat" if hat else "tie"])
    combed(cards, scalp, tie)
    loose(cards, scalp, tie)
    fringe(cards, scalp, shape["parting_hat" if hat else "parting"])
    tail(cards, scalp.at(tie, 0.012), shape["fall_hat" if hat else "fall"])
    if hat:
        hide(cards.edit, scalp)
    return cards.finish(), [material]


def arc(start, end, t):
    """Along the shortest way from one direction to another; t may run past both ends."""
    angle = start.angle(end)
    return ((start * math.sin((1 - t) * angle) + end * math.sin(t * angle)) / math.sin(angle)).normalized()


def pulled(start, tie, t, angle):
    """The way back from the hairline; to a low tie it goes over the head and the ears before it drops."""
    height = tie.z + (max(tie.z, 0.12) - tie.z) * (1 - gm.ramp(abs(angle), 104, 122))
    high = Vector((tie.x, tie.y, height)).normalized()
    return (arc(start, high, t) + (tie - high) * max(0.0, t) ** 3).normalized()


def hairline(angle):
    """Metres under the crown where the hair starts, at this angle from the nose."""
    for (a, high), (b, low) in zip(HAIRLINE, HAIRLINE[1:]):
        if abs(angle) <= b:
            return high + (low - high) * (abs(angle) - a) / (b - a)
    return HAIRLINE[-1][1]


def thickness(direction, t, angle):
    """How far the combed hair stands off the skin: least at the hairline, most over the crown; more at the temples, where faces differ."""
    temple = 0.004 * gm.ramp(abs(angle), 40, 55) * (1 - gm.ramp(abs(angle), 74, 90))
    return temple + (0.005 + 0.008 * max(0.0, direction.z)) * gm.ramp(t, -0.02, 0.22)


def combed(cards, scalp, tie):
    """The hair pulled back to the tie: one closed layer that starts under the skin."""
    columns = []
    for i in range(COLUMNS + 1):
        angle = 360 * (i % COLUMNS) / COLUMNS - 180
        start = scalp.toward(angle, hairline(angle))
        length = start.angle(tie) * 0.1
        stop = 1 - 0.013 / length
        ridge = 0.0022 * noise.noise(Vector((i % COLUMNS * 1.7, 0.5, 0)))
        spots, run = [], 0.0
        for t in (-0.012 / length, 0.0, 0.10, 0.22, 0.38, 0.55, 0.72, 0.87, 1.0):
            t = min(t * stop, stop)
            direction = pulled(start, tie, t, angle)
            lift = -0.007 if t < 0 else 0.0005 + thickness(direction, t, angle) + ridge * gm.ramp(t, 0, 0.3) + 0.007 * gm.ramp(t, 0.8, 1)
            spot = scalp.at(direction, lift)
            run += (spot - spots[-1][0]).length if spots else 0
            spots.append((spot, direction, run))
        columns.append(spots)
    rows = []
    for j in range(len(columns[0])):
        row = []
        for i, spots in enumerate(columns):
            spot, direction, run = spots[j]
            turn = i * TURNS / COLUMNS
            across = 1 - abs(1 - turn % 2)
            beside = columns[(i + 1) % COLUMNS][j][0] - columns[(i - 1) % COLUMNS][j][0]
            slope = beside.cross(spots[min(j + 1, len(spots) - 1)][0] - spots[max(j - 1, 0)][0]).normalized()
            slope = slope if slope.dot(direction) > 0 else -slope
            row.append((spot, slope + direction, {"head": 1.0}, (SCALP[0] + (SCALP[1] - SCALP[0]) * across, min(0.995, run / SCALP_LENGTH))))
        rows.append(row)
    cards.sheet(rows)


def loose(cards, scalp, tie):
    """Locks over the combed layer, so it is not one smooth cap."""
    for i in range(18):
        angle = 20 * i - 170 + 5 * math.sin(i * 2.4)
        start = scalp.toward(angle, hairline(angle) - 0.012)
        spots, outs = [], []
        for k in range(6):
            t = 0.10 + 0.05 * math.sin(i * 1.9) + (0.84 - 0.012 / (start.angle(tie) * 0.1)) * k / 5
            direction = pulled(start, tie, t, angle)
            spots.append(scalp.at(direction, 0.001 + thickness(direction, t, angle) + 0.006 * gm.ramp(t, 0.8, 1)))
            outs.append(direction)
        broad = 0.044 + 0.010 * math.sin(i * 3.1)
        cards.ribbon(spots, outs, lambda t: broad * (1 - 0.55 * t), DENSE[i % 2], bow=0.003, flip=i % 3 == 0, end=0.8, lean=0.3)


def fringe(cards, scalp, parting):
    """Light strands from the parting to the brows, longer to the sides, and locks that frame the face."""
    middle = parting[0]
    count = 17
    for i in range(count):
        sweep = -1 + 2 * i / (count - 1)
        angle = middle * 0.4 + 47 * sweep + 2.5 * math.sin(i * 4.1)
        drop = 0.099 + 0.016 * abs(sweep) ** 2 + 0.009 * math.sin(i * 2.6)
        root = scalp.toward(middle + (angle - middle) * 0.45, parting[1] + 0.006 * (i % 2))
        strip = WISPY[i // 2 % 2] if i % 2 else DENSE[i // 2 % 2]
        hang(cards, scalp, root, scalp.toward(angle, drop), 0.017 + 0.003 * math.sin(i * 1.7), 0.004 + 0.002 * (i % 2), strip, i % 3 == 0)
    for side in (1, -1):
        for k in (0.15, 0.55, 0.95):  # closed hair behind the light locks, or the temple shows between them as pale dashes
            root = scalp.toward(middle * 0.55 * (1 - k) + side * (21 + 37 * k), parting[1] + 0.012 + 0.020 * k)
            hang(cards, scalp, root, scalp.beside(side * (57 + 17 * k), 0.142 - 0.010 * k), 0.024, 0.003, UNDER, side > 0, steps=4)
        for i in range(5):
            k = i / 4
            root = scalp.toward(middle * 0.55 * (1 - k) + side * (21 + 37 * k), parting[1] + 0.010 + 0.020 * k)
            tip = scalp.beside(side * (58 + 17 * k), 0.166 - 0.030 * abs(k - 0.35) + 0.008 * math.sin(i * 2.3 + side))
            hang(cards, scalp, root, tip, 0.018 - 0.004 * k, 0.005 + 0.002 * (i % 2), (DENSE[0], WISPY[0], DENSE[1], WISPY[1], WISPY[0])[i], side > 0)


def hang(cards, scalp, root, tip, broad, lift, strip, flip, steps=7):
    """A lock that rises from the combed hair, clears the hairline and falls along the face."""
    rise = 0.004 if scalp.hat else 0.012
    spots, outs = [], []
    for k in range(steps + 1):
        t = k / steps
        direction = arc(root, tip, t)
        spots.append(scalp.at(direction, lift + rise * math.cos(math.pi / 2 * t ** 1.5), above=spots[-1] if spots else None))
        outs.append(direction)
    cards.ribbon(spots, outs, lambda t: broad * (1 - 0.4 * t), strip, flip=flip)


def bend(points, t):
    while len(points) > 1:
        points = [a.lerp(b, t) for a, b in zip(points, points[1:])]
    return points[0]


def tail(cards, tie, fall):
    points = [tie + Vector(p) for p in fall]

    def weigh(t):
        chest = 0.8 * gm.ramp(t, 0.25, 0.95)
        return {"head": 1 - chest, "spine_03": chest}

    def reach(t):
        return 0.012 + 0.019 * math.sin(math.pi * min(1.0, t * 1.05) ** 0.7) - 0.004 * t

    def frame(t):
        along = bend(points, min(1.0, t + 0.01)) - bend(points, max(0.0, t - 0.01))
        side = along.cross(Vector((0, 1, 0.3))).normalized()
        return bend(points, t), side, side.cross(along).normalized()

    core = [frame(0.75 * k / 8) for k in range(9)]
    cards.tube([f[0] for f in core], [f[2] for f in core], lambda t: reach(t * 0.75) * 0.7 * (1 - 0.9 * t ** 3), UNDER, 7, 0.17, 0.62, lambda t: weigh(t * 0.75))
    ring = [frame(t) for t in (0.03, 0.05, 0.08, 0.10)]
    cards.tube([f[0] for f in ring], [f[2] for f in ring], lambda t: 0.0135 + 0.003 * math.sin(math.pi * t), BAND, 8, 0.3, 0.4, lambda t: {"head": 1.0})
    for i in range(16):
        outer = i % 2
        a = 2 * math.pi * i / 16 + 0.2 * math.sin(i * 2.7)
        last = 0.90 + 0.07 * math.sin(i * 1.9) + 0.05 * outer
        spots, outs = [], []
        for k in range(8):
            t = last * (k / 7) ** 1.25
            middle, side, out = frame(t)
            away = side * math.cos(a) + out * math.sin(a)
            spots.append(middle + away * reach(t) * (0.80 + 0.22 * outer))
            outs.append(away)
        broad = 0.025 + 0.004 * math.sin(i * 2.2)
        cards.ribbon(spots, outs, lambda t: broad * (0.65 + 0.6 * math.sin(math.pi * t ** 0.8) - 0.15 * t), (UNDER, DENSE[0], DENSE[1], DENSE[1])[i % 4], weigh=lambda t: weigh(last * t ** 1.25), flip=i % 3 == 0)


def hide(edit, scalp):
    """Drop what a hat covers."""
    def covered(vertex):
        return vertex.co.z > scalp.rim(math.atan2(vertex.co.x, scalp.skull.y - vertex.co.y)) + 0.014
    bmesh.ops.delete(edit, geom=[f for f in edit.faces if all(covered(v) for v in f.verts)], context="FACES")
    bmesh.ops.delete(edit, geom=[v for v in edit.verts if not v.link_faces], context="VERTS")
