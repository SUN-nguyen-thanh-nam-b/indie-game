"""Short hair: a closed cap over the scalp and locks that follow the way the hair is combed, each lying on the next one's root."""
import math

from mathutils import Vector, noise

import garment_mesh as gm
from hair_strokes import arc, hairline
from hair_textures import BLUNT, CAP, CAP_LENGTH, THIN

COLUMNS, FOLD = 40, 5  # columns, and how many go on the map's strip before it is mirrored
CAP_STEPS = (-0.10, 0.0, 0.07, 0.16, 0.30, 0.48, 0.72, 1.0)
BACK_STEPS = (-0.03, 0.0, 0.03, 0.08, 0.16, 0.27, 0.39, 0.52, 0.66, 0.80, 0.92, 1.0, 1.04)
GOLDEN = math.pi * (3 - math.sqrt(5))


def cap(cards, scalp, edge, whorl, height, parting=None):
    """One closed layer from under the skin at the hairline up to the whorl, height(direction) over the skin.
    parting: (its angle, half its width in degrees), a slit up to the whorl that shows the scalp."""
    middle, slit = parting or (180, 0)
    lines = []
    for i in range(COLUMNS):
        angle = middle + slit + (360 - 2 * slit) * i / (COLUMNS - bool(parting))
        angle = (angle + 180) % 360 - 180
        rim = scalp.toward(angle, hairline(edge, angle) + jitter(i, 0.005))
        far = rim.angle(whorl) * 0.1
        lines.append([(arc(rim, whorl, t), t * far) for t in CAP_STEPS])
    lay_cap(cards, scalp, lines, height, not parting)


def combed_cap(cards, scalp, edge, height, last=86, columns=30):
    """The same for hair combed straight back: from the front and the temples over the head and the ears to the nape."""
    lines = []
    for i in range(columns + 1):
        angle = last * (2 * i / columns - 1)
        start = scalp.toward(angle, hairline(edge, angle) + jitter(i, 0.004))
        end = scalp.toward(math.copysign(180 - abs(angle) * 72 / last, angle), hairline(edge, 180 - abs(angle) * 72 / last))
        lean = math.radians(angle * 0.95)
        over = Vector((math.sin(lean), 0.15, math.cos(lean))).normalized()
        far = (start.angle(over) + over.angle(end)) * 0.09
        lines.append([(arc(arc(start, over, t), arc(over, end, t), t), min(t, 1 - t) * far) for t in BACK_STEPS])
    lay_cap(cards, scalp, lines, height, False, True)


def lay_cap(cards, scalp, lines, height, closed, both_ends=False):
    """lines: columns of (direction, metres inside the hairline), in a ring or not; both_ends: they run from hairline to hairline."""
    count, steps = len(lines), len(lines[0])
    spots = [[scalp.at(d, -0.006 if inside < -0.0001 else 0.001 + height(d) * gm.ramp(inside, -0.002, 0.022)) for d, inside in line] for line in lines]
    runs = []
    for line, row in zip(lines, spots):
        run = [0.0]
        for (_, before), (_, inside), a, b in zip(line, line[1:], row, row[1:]):
            run.append(run[-1] + ((b - a).length if min(before, inside) > -0.0001 else 0))
        runs.append(run)
    rows = []
    for j in range(steps):
        row = []
        for i in range(count + closed):
            k = i % count
            before, after = ((k - 1) % count, (k + 1) % count) if closed else (max(k - 1, 0), min(k + 1, count - 1))
            slope = (spots[after][j] - spots[before][j]).cross(spots[k][min(j + 1, steps - 1)] - spots[k][max(j - 1, 0)]).normalized()
            direction = lines[k][j][0]
            slope = slope if slope.dot(direction) > 0 else -slope
            across = 1 - abs(1 - i / FOLD % 2)
            row.append((spots[k][j], slope + direction, scalp.hold(spots[k][j]), (CAP[0] + (CAP[1] - CAP[0]) * across, 0.012 + down(runs[k][j], runs[k][-1], both_ends))))
        rows.append(row)
    cards.sheet(rows)


def down(run, whole, both_ends):
    """Where on the cap's strip a hair is after this many metres: true to size near a hairline, then stretched to fit."""
    if both_ends:
        run, whole = min(run, whole - run), whole / 2
    near = min(run, 0.02)
    return near / CAP_LENGTH + (run - near) / max(CAP_LENGTH, whole) * 0.86


def scattered(scalp, edge, count, inside=0.006, turn=0.0):
    """Even spots over the hair-covered part of the head, lowest first: (index, direction, angle, drop)."""
    found = []
    for i in range(count):
        up = 1 - 1.75 * (i + 0.5 + jitter(i + 0.5, 1.5)) / count
        around = i * GOLDEN + turn + jitter(i, 0.25)
        direction = Vector((math.sqrt(max(0.0, 1 - up * up)) * math.sin(around), -math.sqrt(max(0.0, 1 - up * up)) * math.cos(around), up))
        angle, drop = scalp.place(direction)
        if drop < hairline(edge, angle) - inside:
            found.append((i, direction, angle, drop))
    return found


def comb(scalp, start, flow, length, lift, steps, edge, over, wave=0.0, seed=0.0):
    """Spots and outward directions of one lock that follows the flow; it ends over(angle) metres past the hairline,
    and lies down on the skin there, at the sides and the nape."""
    spots, outs, direction = [], [], start
    angle, drop = scalp.place(start)
    rooted = gm.ramp(hairline(edge, angle) - drop, -0.002, 0.022)  # no higher than the cap at the root
    for k in range(steps + 1):
        t = k / steps
        way = flow(direction)
        way = (way - direction * way.dot(direction)).normalized()
        side = direction.cross(way)
        angle, drop = scalp.place(direction)
        past = drop - hairline(edge, angle)
        laid = 0.6 * gm.ramp(past, -0.022, 0.004) * gm.ramp(abs(angle), 45, 65)
        spot = scalp.at(direction, lift(t, direction) * (1 - laid) * (rooted + (1 - rooted) * gm.ramp(t, 0, 0.5))) + side * wave * math.sin(seed + 5.5 * t) * t
        spots.append(spot)
        outs.append(direction)
        if past > over(angle) and k >= 2:
            break
        direction = (direction + way * length / steps / max(0.06, (spot - scalp.centre).length)).normalized()
    return spots, outs


def jitter(seed, size):
    return size * noise.noise(Vector((seed * 3.17, 1.3, 0.7)))


def lay(cards, scalp, spots, outs, width, index, thin=False, bow=0.003, taper=0.35, across=(-1, 0, 1), lean=0.45, root=1.0):
    """root: how wide the lock is where it starts; a narrow root does not show as a square end."""
    strips = THIN if thin else BLUNT
    holds = [scalp.hold(spot) for spot in spots]
    cards.ribbon(spots, outs, lambda t: width * (root + (1 - root) * gm.ramp(t, 0, 0.3)) * (1 - taper * t), strips[index % len(strips)], bow=bow, weigh=lambda t: holds[round(t * (len(spots) - 1))], flip=index % 5 < 2, end=0.97, lean=lean, across=across)
