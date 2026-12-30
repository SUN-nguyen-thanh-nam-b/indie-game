"""What the skin pictures lack: a person's own tone, age, weather, stubble and scalp. Works on a picture in MPFB's layout.

A face's "paint" in character_builds.py: gain, older (another picture, its share), lines (how much deeper), flush, stubble, lips and scalp (tints),
warm (how much of the ashen rims and the painted shine of a dark skin goes), fade (light left where shaved hair thins out below the line), parting (its way over
the scalp).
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
SEAM, SEAM_END = 0.9098, 0.0195  # where the lips meet: its u, the corners of the mouth
SHADE = np.array((0.52, 0.35, 0.32))  # what a fold leaves of the skin's colour
SEAM_WIDE, CORNER_WIDE = 0.0028, 0.0047
NOSTRILS = tuple((0.879, side * 0.0064, 0.0045, 0.0042) for side in (1, -1))
CHEEK = ((0.80, 0.87), (0.05, 0.10))
FADE = 0.024
PARTING_WIDE, PARTING_TONE = 0.0040, 0.80
PALE = 0.25  # the share of "warm" for the hands, whose palms are paler than any other skin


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


def shade_mouth(pixels):
    """The fold between the lips and its corners lie in shadow; the game's shadows are too coarse to keep a torch out of there."""
    size = pixels.shape[0]
    v, u = (np.mgrid[0:size, 0:size].astype(np.float32) + 0.5) / size
    away = abs(v - MIDDLE)
    wide = SEAM_WIDE + (CORNER_WIDE - SEAM_WIDE) * soft(away, 0.6 * SEAM_END, SEAM_END)
    far = np.hypot(u - SEAM, np.maximum(0, away - SEAM_END)) / wide
    pixels[..., :3] *= SHADE + (1 - SHADE) * soft(far, 0.2, 1)[..., None]
    return pixels


def cheek_of(colour, u, away):
    """The tone of a face, from its cheeks."""
    return np.median(colour[(u > CHEEK[0][0]) & (u < CHEEK[0][1]) & (abs(away) > CHEEK[1][0]) & (abs(away) < CHEEK[1][1])], axis=0)


def warm(colour, u, away, share):
    """Grey rims take the tone of the cheek, and shine that is painted in goes: the game's lamps bring their own."""
    cheek = cheek_of(colour, u, away)
    grey = colour.mean(axis=2, keepdims=True)
    red = colour[..., :1] / np.maximum(colour[..., 2:], 0.01)
    ashen = (1 - soft(red, 0.80 * cheek[0] / cheek[2], cheek[0] / cheek[2])) * share * (1 - 0.6 * np.clip(spots(u, away, LIPS), 0, 1)[..., None])
    colour = colour + (grey * cheek / cheek.mean() - colour) * ashen
    around = blur(colour, colour.shape[0] // 90).mean(axis=2, keepdims=True)
    colour = colour * (1 + (np.minimum(1, 1.03 * around / np.maximum(grey, 0.01)) - 1) * share)
    return colour * (1 - (1 - SHADE) * np.clip(spots(u, away, NOSTRILS), 0, 1)[..., None])


def fade(colour, u, below, away, left_of_light):
    """Hair shaved ever shorter towards the skin, not cut along a ruler."""
    size = colour.shape[0]
    random = np.random.default_rng(11)
    dots = random.random((size // 2, size // 2)).repeat(2, 0).repeat(2, 1)
    drift = blur(random.random((size // 32, size // 32, 1)).repeat(32, 0).repeat(32, 1).astype(np.float32), size // 64)[..., 0]
    left = 1 - soft(below + 0.012 * (drift - 0.5), 0, FADE * (1 - 0.45 * (1 - soft(abs(away), 0.05, 0.10))))
    share = np.clip(left * (0.35 + 0.65 * left) + 0.7 * (dots - 0.5) * left * (1 - left) * 2, 0, 0.94) * (below > -0.03)
    return colour + (cheek_of(colour, u, away) * left_of_light - colour) * share[..., None]


def part(colour, u, v, way):
    """The bare line between the hair combed to one side and to the other. way: its (u, v) from the forehead back."""
    far = np.full(u.shape, 9.0, dtype=np.float32)
    for (a, b), (c, d) in zip(way, way[1:]):
        t = np.clip(((u - a) * (c - a) + (v - b) * (d - b)) / ((c - a) ** 2 + (d - b) ** 2), 0, 1)
        far = np.minimum(far, np.hypot(u - a - t * (c - a), v - b - t * (d - b)))
    size = colour.shape[0]
    skin = np.median(colour[int((MIDDLE - 0.02) * size):int((MIDDLE + 0.02) * size), int(0.80 * size):int(0.82 * size)].reshape(-1, 3), axis=0)
    return colour + (skin * PARTING_TONE - colour) * (1 - soft(far, 0.4 * PARTING_WIDE, PARTING_WIDE))[..., None]


def paint(pixels, look, hairline, older=None):
    """pixels: a square picture; older: a second one that is mixed in."""
    colour = pixels[..., :3]
    if older is not None:
        colour += (older[..., :3] - colour) * look["older"][1]
    size = pixels.shape[0]
    v, u = (np.mgrid[0:size, 0:size].astype(np.float32) + 0.5) / size
    away = v - MIDDLE
    if "warm" in look:
        colour = warm(colour, u, away, look["warm"] * np.where(on_head(u, v), 1, PALE)[..., None])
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
    if "parting" in look:
        colour = part(colour, u, v, look["parting"])
    if "stubble" in look:
        beard = soft(u - np.interp(abs(away), *BEARD_LINE), -0.006, 0.026) * (1 - soft(u, *BEARD_END)) * (1 - soft(abs(away), *BEARD_SIDE)) * (1 - lips[..., 0])
        dots = np.random.default_rng(7).random((size // 2, size // 2)).repeat(2, 0).repeat(2, 1)
        share = beard * look["stubble"] * (0.55 + 0.9 * dots)
        colour += (np.array(STUBBLE) - colour) * np.clip(share, 0, 1)[..., None]
    colour = colour * (1 + (np.array(look.get("gain", (1, 1, 1))) - 1) * (1 - hair))
    if "fade" in look:
        colour = np.where(on_head(u, v)[..., None], fade(colour, u, below - nape, away, look["fade"]), colour)
    pixels[..., :3] = np.clip(colour, 0, 1)
    return pixels
