"""Hair as one solid mass: Kofi's short coils and Amara's cornrows, gathered into hanging braids."""
import math

from mathutils import Vector

import garment_mesh as gm
from hair_cards import Cards
from hair_flow import jitter
from hair_solid_textures import ROUND, ROW
from hair_strokes import arc, bend, hairline, hide
from outfit_materials import tile


def along_edge(scalp, edge, last, step, uneven=0.0):
    """Directions along the hairline from -last to last degrees, closer together than step metres; every corner is kept."""
    points = [(a, drop) for a, drop in edge if a < last] + [(last, hairline(edge, last))]
    half = []
    for (a, high), (b, low) in zip(points, points[1:]):
        parts = max(1, math.ceil(math.hypot(math.radians(b - a) * 0.075, low - high) / step))
        half += [(a + (b - a) * k / parts, high + (low - high) * k / parts) for k in range(parts)]
    half.append(points[-1])
    return [scalp.toward(a, drop + jitter(a, uneven)) for a, drop in [(-a, drop) for a, drop in reversed(half[1:])] + half]


def slopes(spots, closed):
    """Normals of a grid of spots, spots[column][row]."""
    count, last = len(spots), len(spots[0]) - 1
    found = []
    for k, line in enumerate(spots):
        before, after = ((k - 1) % count, (k + 1) % count) if closed else (max(k - 1, 0), min(k + 1, count - 1))
        found.append([(spots[after][j] - spots[before][j]).cross(line[min(j + 1, last)] - line[max(j - 1, 0)]).normalized() for j in range(last + 1)])
    return found


class Cropped:
    """Very short coils with a clean line at the brow, the temples and the neck."""
    edge = ((0, 0.041), (22, 0.041), (36, 0.044), (41, 0.052), (47, 0.074), (53, 0.090), (59, 0.108), (62, 0.128), (71, 0.130), (74, 0.119), (80, 0.110),
            (92, 0.105), (102, 0.110), (109, 0.126), (116, 0.148), (126, 0.164), (150, 0.169), (180, 0.170))
    whorl = Vector((0, 0.45, 1)).normalized()
    material = "chr_hair_cropped_black"
    rise = ((-0.003, -0.004), (0.0012, 0.0014), (0.007, 0.0032))  # metres inside the hairline, metres over the skin

    def __init__(self, scalp):
        self.scalp = scalp

    def build(self, cards):
        scalp, size = self.scalp, tile(self.material)
        rims = along_edge(scalp, self.edge, 180, 0.016, 0.003)[:-1]
        lines, spots = [], []
        for i, rim in enumerate(rims):
            far = rim.angle(self.whorl)
            steps = [(inside / 0.1 / far, lift) for inside, lift in self.rise] + [(t, 0.0034 + jitter(i + 9 * t, 0.0010)) for t in (0.16, 0.30, 0.45, 0.62, 0.80)] + [(1.0, 0.0036)]
            line = [arc(rim, self.whorl, t) for t, _ in steps]
            lines.append(line)
            spots.append([scalp.at(d, lift + scalp.crest(d) * gm.ramp(t, 0.03, 0.16)) for d, (t, lift) in zip(line, steps)])
        side = self.whorl.cross(Vector((1, 0, 0))).normalized()
        flat = []
        for line in spots:  # the map laid out flat from the whorl, true to size along each hair's way there
            runs = [0.0]
            for a, b in zip(line[::-1], line[-2::-1]):
                runs.append(runs[-1] + (b - a).length)
            away = (line[4] - line[-1])
            away -= self.whorl * away.dot(self.whorl)
            away.normalize()
            flat.append([(run * away.x / size, run * away.dot(side) / size) for run in reversed(runs)])
        normals = slopes(spots, True)
        rows = []
        for j in range(len(spots[0])):
            row = []
            for i in [*range(len(spots)), 0]:
                normal = normals[i][j] if normals[i][j].dot(lines[i][j]) > 0 else -normals[i][j]
                normal = normal + lines[i][j] * (0.8 if j > 2 else 0)
                row.append((spots[i][j], normal if normal.length > 0.5 else self.whorl, scalp.hold(spots[i][j]), flat[i][j]))
            rows.append(row)
        cards.sheet(rows)


class Braided:
    """Rows braided flat to the scalp, run back to the nape and tied there; the ends hang down the back."""
    edge = ((0, 0.040), (25, 0.043), (40, 0.054), (50, 0.074), (57, 0.092), (64, 0.104), (74, 0.106), (84, 0.102), (94, 0.100), (102, 0.106), (110, 0.122), (120, 0.140), (128, 0.150))
    material = "chr_hair_braids_black"
    tie, tie_hat = 0.140, 0.152
    rows, last = 15, 126
    profile = (0.0, 0.72, 1.0, 0.72)  # across one row
    steps = (-0.02, 0.004, 0.03, 0.09, 0.18, 0.28, 0.38, 0.48, 0.58, 0.69, 0.80, 0.90, 0.97)
    braids = 10
    # the way of the middle braid from the tie (back, down), and how far the outer ones spread (left)
    fall = ((0, 0, 0), (0.0, 0.052, 0.010), (0.0, 0.116, -0.016), (0.0, 0.088, -0.130), (0.0, 0.060, -0.285))
    fall_hat = ((0, 0, 0), (0.0, 0.060, 0.020), (0.0, 0.128, -0.006), (0.0, 0.092, -0.120), (0.0, 0.062, -0.265))
    spread = (0.016, 0.030, 0.046, 0.050, 0.046)

    def __init__(self, scalp):
        self.scalp = scalp

    def build(self, cards):
        knot = self.scalp.toward(180, self.tie_hat if self.scalp.hat else self.tie)
        self.cornrows(cards, knot)
        self.hang(cards, self.scalp.at(knot, 0.010))

    def cornrows(self, cards, knot):
        scalp, size = self.scalp, tile(self.material)
        fine = along_edge(scalp, self.edge, self.last, 0.004)
        rims = [scalp.at(d, 0) for d in fine]
        runs = [0.0]
        for a, b in zip(rims, rims[1:]):
            runs.append(runs[-1] + (b - a).length)
        columns = self.rows * len(self.profile)
        wide = runs[-1] / self.rows
        lines, spots = [], []
        for i in range(columns + 1):
            want = runs[-1] * i / columns
            k = next(k for k in range(1, len(runs)) if runs[k] >= want - 1e-9)
            start = fine[k - 1].lerp(fine[k], (want - runs[k - 1]) / (runs[k] - runs[k - 1])).normalized()
            across = 2 * i / columns - 1
            line = [self.way(start, knot, across, t) for t in self.steps]
            lines.append(line)
            high = self.profile[i % len(self.profile)]
            spots.append([scalp.at(d, -0.004 if t < 0 else 0.0012 + scalp.crest(d) * gm.ramp(t, 0.03, 0.15) + high * self.height(t, wide)) for d, t in zip(line, self.steps)])
        normals = slopes(spots, False)
        for r in range(self.rows):
            first = r * len(self.profile)
            sheet = []
            run, shift = 0.0, jitter(r, 1.0)
            for j in range(len(self.steps)):
                run += (spots[first + 2][j] - spots[first + 2][j - 1]).length if j else 0
                row = []
                for c in range(len(self.profile) + 1):
                    normal = normals[first + c][j]
                    normal = normal if normal.dot(lines[first + c][j]) > 0 else -normal
                    row.append((spots[first + c][j], normal, scalp.hold(spots[first + c][j]), (ROW[0] + (ROW[1] - ROW[0]) * c / len(self.profile), shift + run / size)))
                sheet.append(row)
            cards.sheet(sheet)

    def way(self, start, knot, across, t):
        """Back over the head and the ears, then down to the knot."""
        lean = math.radians(across * 88)
        end = (knot + Vector((0.22 * across, 0, 0.16 * (1 - abs(across))))).normalized()
        over = Vector((math.sin(lean), 0.55, math.cos(lean) - 0.1)).normalized()
        over = over.lerp((start + end).normalized(), gm.ramp(abs(across), 0.70, 0.90)).normalized()
        return arc(arc(start, over, t), arc(over, end, t), t)

    def height(self, t, wide):
        return min(0.0062, 0.4 * wide) * gm.ramp(t, -0.02, 0.07) * (1 - 0.25 * gm.ramp(t, 0.75, 1.0))

    def hang(self, cards, knot):
        size = tile(self.material)
        path = [knot + Vector(p) for p in (self.fall_hat if self.scalp.hat else self.fall)]
        root = self.scalp.hold(knot)
        ring = [knot - Vector((0, 0.010, 0)), *(bend(path, t) for t in (0.03, 0.10))]
        self.tube(cards, ring, lambda t: 0.017 + 0.003 * math.sin(math.pi * t), lambda t: 1.5, 8, 0.0, size, lambda t: root)
        for i in range(self.braids):
            inner = i % 2
            side = (2 * i / (self.braids - 1) - 1) * (0.8 if inner else 1.0)
            lift = 0.008 * (1 - inner * 1.6)
            points = [p + Vector((side * wide + jitter(i + 0.3, 0.008) * k / 4, lift * (0.5 + 0.12 * k) - 0.006 * abs(side) * k / 2, 0)) for k, (p, wide) in enumerate(zip(path, self.spread))]
            last = 0.90 + jitter(i + 20, 0.16)
            thick = 0.0078 + jitter(i + 50, 0.0012)
            spots = [bend(points, last * k / 7) for k in range(8)]
            def weigh(t):
                chest = 0.9 * gm.ramp(t, 0.12, 0.55)
                return {"spine_03": chest, **{bone: weight * (1 - chest) for bone, weight in root.items()}}
            self.tube(cards, spots, lambda t: thick * (1.0 if t < 0.93 else 0.55), lambda t: 1.0, 5, jitter(i + 70, 1.0), size, weigh)

    def tube(self, cards, spots, reach, flat, sides, shift, size, weigh):
        """A closed plait along spots, with a lid at its lower end."""
        rows, last, run = [], len(spots) - 1, 0.0
        for i, spot in enumerate(spots):
            t = i / last
            way = (spots[min(i + 1, last)] - spots[max(i - 1, 0)]).normalized()
            side = way.cross(Vector((0, 1, 0.4))).normalized()
            out = side.cross(way).normalized()
            run += (spot - spots[i - 1]).length if i else 0
            row = []
            for j in range(sides + 1):
                a = 2 * math.pi * j / sides
                away = side * math.cos(a) * flat(t) + out * math.sin(a)
                row.append((spot + away * reach(t), away, weigh(t), (ROUND[0] + (ROUND[1] - ROUND[0]) * j / sides, shift + run / size)))
            rows.append(row)
        tip = spots[-1] + way * reach(1) * 0.8
        rows.append([(tip, way, weigh(1), (uv[0], uv[1] + 0.05)) for _, _, _, uv in rows[-1]])
        cards.sheet(rows)


def solid(style, person, scalp):
    cards = Cards(person)
    style(scalp).build(cards)
    if scalp.hat:
        hide(cards.edit, scalp, sink=0.010)
    return cards.finish(), [style.material]
