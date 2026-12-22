"""Fake windows hung on outer walls: a glowing pane with velvet curtains, the same torn, or boarded over.

Same conventions as the other prop modules: Unity space, floor centre on the origin, the back against the wall at -Z.
1.3 x 1.92 m; Unity hangs them 0.9 m up. Each curtain panel is cloth-simulated (cloth_drape.hang): hooked on the rod,
gathered into pleats and, on the whole window, tied back at TIE_Y.
"""
import functools
import math
import random

import blender_common as bc
import cloth_drape as cd
import unity_space as us

WOOD = "wood_dark"
METAL = "metal_old"
GLOW = "window_glow"
VELVET = "fabric_velvet"
CORD = "brass"
BACK = -0.06
ROD_Y = 1.9
TOP = 1.88
HEM = 0.06
TIE_Y = 0.9
CURTAIN_Z = 0.055
OUTER = 0.59
INNER = 0.28
PLEAT = (0.02, 0.09)
TIE_SQUEEZE = 0.62


def frame():
    parts = [
        us.box("Glass", (0.84, 1.64, 0.01), (0.0, 0.9, BACK + 0.02), GLOW, bevel=0.0),
        us.box("Sill", (1.1, 0.04, 0.11), (0.0, 0.02, BACK + 0.055), WOOD),
        us.box("MuntinV", (0.03, 1.64, 0.03), (0.0, 0.9, BACK + 0.035), WOOD),
    ]
    for x in (-1, 1):
        parts.append(us.box("Side", (0.08, 1.8, 0.08), (x * 0.46, 0.9, BACK + 0.04), WOOD))
    for y in (0.04, 1.76):
        parts.append(us.box("Rail", (1.0, 0.08, 0.08), (0.0, y, BACK + 0.04), WOOD))
    for y in (0.62, 1.18):
        parts.append(us.box("MuntinH", (0.84, 0.03, 0.03), (0.0, y, BACK + 0.035), WOOD))
    return parts


def _arc(depth, period, steps=32):
    """Length of one period of `depth * sin`, i.e. the cloth one pleat takes up."""
    points = [(period * i / steps, depth * math.sin(2 * math.pi * i / steps)) for i in range(steps + 1)]
    return sum(math.dist(p, q) for p, q in zip(points, points[1:]))


@functools.lru_cache(maxsize=None)
def _depth_for(period, cloth):
    low, high = 0.0, cloth
    for _ in range(40):
        middle = (low + high) / 2
        low, high = (middle, high) if _arc(middle, period) < cloth else (low, middle)
    return low


def _panel(side, tied, pinned_share, holes, ragged, seed):
    """One curtain: `side` -1 left / +1 right; pinned_share = how much of the rod (from the inner edge) still holds it."""
    depth, period = PLEAT
    width, height = OUTER - INNER, TOP - HEM
    pleats = width / period
    per_pleat = _arc(depth, period)
    cloth = pleats * per_pleat

    def squeeze(y):
        return 1 - TIE_SQUEEZE * math.exp(-(((y - TIE_Y) / 0.32) ** 2)) if tied else 1.0

    def place(a, b):
        s = a / cloth + 0.5
        y = TOP - (b + height / 2)
        k = squeeze(y)
        bunch = _depth_for(round(period * k, 4), per_pleat)
        return side * (OUTER - s * width * k), y, CURTAIN_Z + bunch * math.sin(2 * math.pi * s * pleats)

    def pinned(x, y, z):
        hooked = y > TOP - 0.01 and abs(x) < INNER + width * pinned_share + 0.01
        return hooked or (tied and abs(y - TIE_Y) < 0.02)

    rng = random.Random(seed)
    jags = [rng.uniform(0.0, 0.28) for _ in range(9)]

    def trim(a, b):
        if not ragged:
            return True
        reach = jags[min(8, int((a / cloth + 0.5) * 9))]
        return b + height / 2 < height - reach

    wall = cd.proxy("Wall", (1.6, 2.0, 0.04), (0.0, 1.0, 0.0))
    panel = cd.hang("Curtain", (cloth, height), TOP, CURTAIN_Z, [wall], VELVET, cells=20, rows=40, frames=60, holes=holes,
                    seed=seed, place=place, pinned=pinned, trim=trim)
    cd.remove([wall])
    parts = [panel]
    if tied:
        middle = side * (OUTER - width * (1 - TIE_SQUEEZE) / 2)
        parts.append(us.box("TieBack", (width * (1 - TIE_SQUEEZE) + 0.03, 0.03, 0.012), (middle, TIE_Y, CURTAIN_Z + 0.035), CORD))
        parts.append(us.ball("Tassel", 0.018, (side * (OUTER - 0.02), TIE_Y - 0.07, CURTAIN_Z + 0.035), CORD, scale=(1.0, 1.8, 1.0)))
    return parts


def _rod():
    return us.box("CurtainRod", (1.24, 0.03, 0.03), (0.0, ROD_Y, CURTAIN_Z), METAL)


def fake_window():
    return us.settle(frame() + [_rod()] + _panel(-1, True, 1.0, 0, False, 1) + _panel(1, True, 1.0, 0, False, 2))


def fake_window_torn():
    return us.settle(frame() + [_rod()] + _panel(-1, True, 1.0, 4, True, 3) + _panel(1, False, 0.5, 3, True, 4))


def boarded_window():
    parts = frame()
    for i, (y, tilt) in enumerate(((0.3, 0.06), (0.75, -0.04), (1.2, 0.08), (1.6, -0.05))):
        parts.append(bc.box(f"Board{i}", (1.1, 0.025, 0.14), us.point(0.0, y, BACK + 0.1025), WOOD, rotation=(0.0, tilt, 0.0)))
    return parts


MODELS = {"fake_window": fake_window, "fake_window_torn": fake_window_torn, "boarded_window": boarded_window}
