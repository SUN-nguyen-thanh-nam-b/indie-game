"""What the skin pictures lack: a person's own tone, age, weather, stubble and scalp. Works on a picture in MPFB's layout.

A face's "paint" in character_builds.py: gain, older (another picture, its share), lines (how much deeper), flush, stubble, lips and scalp (tints).
Its "hairline" is where its hair item ends: away from the middle line, and the u there.
"""
import numpy as np

MIDDLE = 0.4832  # the face lies on its side: up is towards smaller u, and v runs from ear to ear about this line
LIPS = ((0.911, 0.0, 0.017, 0.031),)
RED = ((0.868, 0.0, 0.020, 0.019), (0.862, 0.05, 0.036, 0.06), (0.862, -0.05, 0.036, 0.06), (0.85, 0.147, 0.03, 0.025), (0.85, -0.147, 0.03, 0.025))
BARE, TEMPLE = 0.028, (0.115, 0.135)  # how far below a hairline the pictures' own short hair is gone; where the forehead ends
NAPE = ((0.12, 0.14, 0.19), (0, 0.012, 0.028))  # behind the ears the pictures' short hair stays, this far below the line
HEAD_EDGE, HANDS_END = 0.639, (0.246, 0.6875)  # the hands lie left of the edge and below a slanting line
# away from the middle line, the u where the beard begins
BEARD_LINE = ((0, 0.012, 0.034, 0.045, 0.08, 0.105, 0.12), (0.889, 0.886, 0.893, 0.899, 0.884, 0.862, 0.845))
BEARD_SIDE = (0.115, 0.15)
BEARD_END = (0.962, 0.99)
STUBBLE = (0.30, 0.27, 0.27)


def soft(value, low, high):
    t = np.clip((value - low) / (high - low), 0, 1)
    return t * t * (3 - 2 * t)


def on_head(u, v):
    """The left hand's palm reaches past the corner of the head's piece."""
    return (u > HEAD_EDGE) & (v > HANDS_END[0] - HANDS_END[1] * (u - HEAD_EDGE))


def spots(u, away, places):
    """1 in the middle of each oval, 0 at its edge."""
    return sum(1 - soft(np.hypot((u - x) / wide, (away - y) / high), 0.35, 1) for x, y, wide, high in places)


def blur(pixels, size):
    """A box blur of the colours, done twice."""
    for axis in (0, 1) * 2:
        pad = [(size + 1, size) if i == axis else (0, 0) for i in range(3)]
        total = np.cumsum(np.pad(pixels, pad, mode="edge"), axis=axis, dtype=np.float64)
        count, step = pixels.shape[axis], 2 * size + 1
        pixels = ((np.take(total, range(step, step + count), axis) - np.take(total, range(count), axis)) / step).astype(np.float32)
    return pixels


def clear_forehead(colour, below, away, line):
    """The pictures' people have lower hairlines: their short hair goes, or it shows as a shaved band. below: how far under the line."""
    smooth = blur(colour, colour.shape[0] // 100)
    skin = smooth[np.arange(len(line)), ((line + BARE) * colour.shape[1]).astype(int)][:, None]
    share = soft(below, -0.012, -0.002) * (1 - soft(below, BARE / 2, BARE)) * (1 - soft(abs(away), *TEMPLE))
    return colour * (1 + (skin / smooth - 1) * share[..., None])


def paint(pixels, look, hairline, older=None):
    """pixels: a square picture; older: a second one that is mixed in."""
    colour = pixels[..., :3]
    if older is not None:
        colour += (older[..., :3] - colour) * look["older"][1]
    size = pixels.shape[0]
    v, u = (np.mgrid[0:size, 0:size].astype(np.float32) + 0.5) / size
    away = v - MIDDLE
    if "lines" in look:
        face = (u > 0.77) & (abs(away) < 0.2)
        colour += np.minimum(colour - blur(colour, size // 170), 0.02) * (look["lines"] * face)[..., None]
    if "flush" in look:
        veins = np.random.default_rng(3).random((size // 16, size // 16, 1)).repeat(16, 0).repeat(16, 1)
        red = np.clip(spots(u, away, RED), 0, 1)[..., None] * look["flush"] * (0.6 + 0.8 * blur(veins.astype(np.float32), 8))
        colour *= 1 - red * np.array((0.04, 0.30, 0.28))
    lips = np.clip(spots(u, away, LIPS), 0, 1)[..., None]
    colour *= 1 + lips * (np.array(look.get("lips", (1, 1, 1))) - 1)
    line = np.interp(abs(away[:, 0]), *hairline)
    below = u - line[:, None]
    nape = np.interp(abs(away), *NAPE)
    hair = (on_head(u, v) * (1 - soft(below - nape, -0.014, 0.002 + nape / 2)))[..., None]
    if "scalp" in look:
        colour = clear_forehead(colour, below, away, line)
        tinted = colour.mean(axis=2, keepdims=True) * np.array(look["scalp"])
        colour += (tinted - colour) * hair
    if "stubble" in look:
        beard = soft(u - np.interp(abs(away), *BEARD_LINE), -0.006, 0.026) * (1 - soft(u, *BEARD_END)) * (1 - soft(abs(away), *BEARD_SIDE)) * (1 - lips[..., 0])
        dots = np.random.default_rng(7).random((size // 2, size // 2)).repeat(2, 0).repeat(2, 1)
        share = beard * look["stubble"] * (0.55 + 0.9 * dots)
        colour += (np.array(STUBBLE) - colour) * np.clip(share, 0, 1)[..., None]
    pixels[..., :3] = np.clip(colour * (1 + (np.array(look.get("gain", (1, 1, 1))) - 1) * (1 - hair)), 0, 1)
    return pixels
