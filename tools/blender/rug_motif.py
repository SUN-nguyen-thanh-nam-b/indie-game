"""Numpy fields for a self-drawn oriental rug: border bands with rosettes and a vine, a central medallion with
pendants, corner quarter-medallions and a small lattice of flowers in the field.

Fields are (H, W) arrays; column = along the rug's length, row 0 = one long edge. Distances are in metres.
"""
import numpy as np

FIELD, BORDER, LINE, GUARD, MEDALLION, ACCENT, CENTRE, TRELLIS = range(8)


def grid(width, height, length, across):
    x = (np.arange(width) + 0.5) / width * length
    y = (np.arange(height) + 0.5) / height * across
    return np.meshgrid(x, y)


def noise(width, height, cells, seed):
    """Smooth value noise with `cells` lattice cells along the width."""
    rng = np.random.default_rng(seed)
    rows = max(2, int(cells * height / width)) + 2
    lattice = rng.random((rows, cells + 2))
    gx = np.linspace(0, cells, width, endpoint=False)
    gy = np.linspace(0, rows - 2, height, endpoint=False)
    ix, iy = gx.astype(int), gy.astype(int)
    fx, fy = gx - ix, gy - iy
    fx, fy = fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy)
    a = lattice[np.ix_(iy, ix)] * (1 - fx) + lattice[np.ix_(iy, ix + 1)] * fx
    b = lattice[np.ix_(iy + 1, ix)] * (1 - fx) + lattice[np.ix_(iy + 1, ix + 1)] * fx
    return a * (1 - fy[:, None]) + b * fy[:, None]


def fbm(width, height, cells, seed, octaves=4):
    total, weight, norm = np.zeros((height, width)), 1.0, 0.0
    for octave in range(octaves):
        total += weight * noise(width, height, cells * 2 ** octave, seed + octave)
        norm += weight
        weight *= 0.5
    return total / norm


def _petals(dx, dy, radius, petals, depth):
    angle = np.arctan2(dy, dx)
    return np.hypot(dx, dy) < radius * (1 - depth + depth * np.abs(np.cos(angle * petals / 2)))


def _medallion(dx, dy, a, b):
    """Lozenge between an ellipse and a diamond; 1 on its outline, < 1 inside."""
    return 0.5 * np.hypot(dx / a, dy / b) + 0.5 * (np.abs(dx) / a + np.abs(dy) / b)


def labels(width, height, length, across, border=0.2, repeat=0.2):
    x, y = grid(width, height, length, across)
    edge = np.minimum.reduce([x, length - x, y, across - y])
    out = np.full((height, width), FIELD)

    band = (edge >= 0.05) & (edge < 0.05 + border)
    out[band] = BORDER
    along = np.where(np.minimum(y, across - y) <= np.minimum(x, length - x), x, y)
    middle = edge - (0.05 + border / 2)
    local = np.mod(along, repeat) - repeat / 2
    swing = border * 0.24
    out[band & (np.abs(middle - swing * np.sin(2 * np.pi * along / repeat)) < 0.005)] = LINE
    for side in (-1, 1):
        out[band & _petals(local - side * repeat / 4, middle + side * swing, border * 0.11, 2, 0.6)] = LINE
    out[band & _petals(local, middle, border * 0.3, 8, 0.35)] = ACCENT
    out[band & _petals(local, middle, border * 0.17, 8, 0.2)] = CENTRE
    out[band & (np.hypot(local, middle) < border * 0.06)] = ACCENT

    inner = 0.05 + border
    out[(edge < 0.02) | ((edge >= inner + 0.02) & (edge < inner + 0.035))] = GUARD
    out[((edge >= 0.02) & (edge < 0.05)) | ((edge >= inner) & (edge < inner + 0.02))] = LINE

    field = edge >= inner + 0.035
    span_x, span_y = length / 2 - inner, across / 2 - inner
    cx, cy = x - length / 2, y - across / 2
    lattice = 0.16
    diagonal = np.minimum(np.abs(np.mod(cx + cy, lattice) - lattice / 2), np.abs(np.mod(cx - cy, lattice) - lattice / 2))
    out[field & (diagonal < 0.004)] = TRELLIS
    lx, ly = np.mod(cx, lattice) - lattice / 2, np.mod(cy, lattice) - lattice / 2
    odd = (np.floor(cx / lattice) + np.floor(cy / lattice)) % 2 == 1
    out[field & odd & _petals(lx, ly, 0.026, 4, 0.5)] = ACCENT
    out[field & ~odd & (np.abs(lx) + np.abs(ly) < 0.016)] = LINE

    m = _medallion(cx, cy, span_x * 0.42, span_y * 0.62)
    out[field & (m < 1.0)] = LINE
    out[field & (m < 0.96)] = MEDALLION
    out[field & (m < 0.88) & (m >= 0.86)] = LINE
    angle = np.arctan2(cy / span_y, cx / span_x)
    dots = (np.abs(m - 0.77) < 0.035) & (np.cos(angle * 24) > 0.55)
    out[field & dots] = ACCENT
    out[field & _petals(cx, cy, span_y * 0.38, 12, 0.3)] = ACCENT
    out[field & _petals(cx, cy, span_y * 0.27, 12, 0.3)] = CENTRE
    out[field & _petals(cx, cy, span_y * 0.16, 8, 0.4)] = ACCENT
    out[field & (np.hypot(cx, cy) < span_y * 0.06)] = CENTRE
    for side in (-1, 1):
        tip = _medallion(cx - side * span_x * 0.56, cy, span_x * 0.1, span_y * 0.16)
        out[field & (tip < 1.0)] = ACCENT
        out[field & (tip < 0.55)] = CENTRE
    corner = _medallion(np.abs(cx) - (length / 2 - inner), np.abs(cy) - (across / 2 - inner), span_x * 0.3, span_y * 0.45)
    out[field & (corner < 1.0) & (m >= 1.0)] = BORDER
    out[field & (corner < 0.9) & (corner >= 0.8) & (m >= 1.0)] = ACCENT

    return out, x, y, edge


def worn_path(x, y, length, across, fbm_field):
    """How bare the pile is: strongest down the middle of the length, broken up by noise."""
    path = np.exp(-((y - across / 2) / (across * 0.24)) ** 2) * np.clip(1.2 - np.abs(x - length / 2) / length, 0, 1)
    return np.clip((path * 1.4 + (fbm_field - 0.5) * 1.2) - 0.45, 0, 1)
