"""Numpy fields for a self-drawn damask: a mirrored bouquet in a half-drop repeat, plus tileable noise.

Every field is an (N, N) float array over one texture tile; row 0 is the bottom of the image.
"""
import numpy as np

COLUMNS = 4
ROWS = 3


def tile_coords(size):
    t = (np.arange(size) + 0.5) / size
    return np.meshgrid(t, t)


def value_noise(size, cells, seed):
    rng = np.random.default_rng(seed)
    grid = rng.random((cells, cells))
    x, y = tile_coords(size)
    gx, gy = x * cells, y * cells
    ix, iy = np.floor(gx).astype(int), np.floor(gy).astype(int)
    fx, fy = gx - ix, gy - iy
    fx, fy = fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy)
    x0, x1, y0, y1 = ix % cells, (ix + 1) % cells, iy % cells, (iy + 1) % cells
    top = grid[y0, x0] * (1 - fx) + grid[y0, x1] * fx
    bottom = grid[y1, x0] * (1 - fx) + grid[y1, x1] * fx
    return top * (1 - fy) + bottom * fy


def fbm(size, base, seed, octaves=4):
    total, weight, norm = np.zeros((size, size)), 1.0, 0.0
    for octave in range(octaves):
        total += weight * value_noise(size, base * 2 ** octave, seed + octave)
        norm += weight
        weight *= 0.5
    return total / norm


def _ellipse(x, y, cx, cy, a, b, angle, aa, serration=0.0):
    c, s = np.cos(angle), np.sin(angle)
    dx, dy = x - cx, y - cy
    u, v = dx * c + dy * s, -dx * s + dy * c
    along = np.clip(u / a, -1, 1)
    edge = 1.0 + serration * np.sin(along * 9.0 * np.pi) * (1 - along ** 2)
    q = np.sqrt((u / a) ** 2 + (v / (b * edge)) ** 2)
    return np.clip((1 - q) * b / aa, 0, 1)


def _disc(x, y, cx, cy, r, aa):
    return np.clip((r - np.hypot(x - cx, y - cy)) / aa, 0, 1)


def _ring(x, y, cx, cy, r, width, aa, start, end):
    d = np.hypot(x - cx, y - cy)
    theta = np.arctan2(y - cy, x - cx)
    inside = np.clip((width / 2 - np.abs(d - r)) / aa, 0, 1)
    return inside * ((theta >= start) & (theta <= end))


def _rosette(x, y, cx, cy, r, petals, aa):
    d = np.hypot(x - cx, y - cy)
    theta = np.arctan2(y - cy, x - cx)
    edge = r * (0.55 + 0.45 * np.abs(np.cos(petals / 2 * theta)))
    return np.clip((edge - d) / aa, 0, 1)


def _ogee(x, y, reach, width, aa):
    edge = reach * np.cos(np.pi * np.clip(y, -1, 1) / 2) ** 0.85
    return np.clip((width / 2 - np.abs(x - edge)) / aa, 0, 1) * (np.abs(y) < 0.97)


def bouquet(u, v, aa):
    """Coverage of the main motif in cell space u, v in [-1, 1]; mirrored about u = 0."""
    x, y = np.abs(u), v
    parts = [
        np.clip((0.025 - x) / aa, 0, 1) * ((y > -0.72) & (y < 0.45)),
        _rosette(x, y, 0.0, 0.42, 0.3, 9, aa) * (y > 0.3),
        _ellipse(x, y, 0.3, 0.05, 0.34, 0.12, 0.65, aa, serration=0.18),
        _ellipse(x, y, 0.24, -0.42, 0.25, 0.085, -0.55, aa, serration=0.15),
        _ellipse(x, y, 0.13, 0.62, 0.16, 0.05, 1.2, aa),
        _disc(x, y, 0.0, -0.78, 0.075, aa),
        _ring(x, y, 0.6, 0.42, 0.13, 0.045, aa, -2.4, 1.6),
        _ring(x, y, 0.58, -0.2, 0.11, 0.04, aa, -1.2, 2.6),
        _rosette(x, y, 1.0, 1.0, 0.16, 4, aa),
        _rosette(x, y, 1.0, -1.0, 0.16, 4, aa),
        _rosette(x, y, 1.0, 0.0, 0.16, 4, aa),
        _ogee(x, y, 0.93, 0.03, aa),
        _ogee(x, y, 0.86, 0.015, aa),
        _ellipse(x, y, 0.82, 0.55, 0.12, 0.04, -0.9, aa),
        _ellipse(x, y, 0.82, -0.55, 0.12, 0.04, 0.9, aa),
    ]
    shape = np.maximum.reduce(parts)
    veins = np.clip((0.012 - np.abs(y - 0.05 - (x - 0.3) * np.tan(0.65))) / aa, 0, 1) * ((x > 0.08) & (x < 0.55))
    veins += _disc(x, y, 0.0, 0.42, 0.07, aa)
    return np.clip(shape - 0.8 * np.clip(veins, 0, 1), 0, 1)


def damask(size):
    """Pattern coverage over a whole tile: COLUMNS x ROWS cells, odd columns dropped by half a row."""
    x, y = tile_coords(size)
    col = np.floor(x * COLUMNS)
    drop = (col % 2) * 0.5
    cy = (y * ROWS + drop) % 1.0
    u = (x * COLUMNS - col) * 2 - 1
    v = cy * 2 - 1
    aa = 2.0 * COLUMNS / size
    return bouquet(u, v, aa)


def normal_from_height(height, strength):
    dx = (np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)) * 0.5
    dy = (np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)) * 0.5
    n = np.stack([-dx * strength, -dy * strength, np.ones_like(height)], axis=-1)
    return n / np.linalg.norm(n, axis=-1, keepdims=True)


def blur(field, passes=2):
    for _ in range(passes):
        field = (field + np.roll(field, 1, 0) + np.roll(field, -1, 0) + np.roll(field, 1, 1) + np.roll(field, -1, 1)) / 5
    return field
