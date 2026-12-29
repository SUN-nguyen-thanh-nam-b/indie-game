"""Strokes every hair style shares: the way over the skull, locks that hang, and what a hat hides."""
import math

import bmesh


def arc(start, end, t):
    """Along the shortest way from one direction to another; t may run past both ends."""
    angle = start.angle(end)
    return ((start * math.sin((1 - t) * angle) + end * math.sin(t * angle)) / math.sin(angle)).normalized()


def hairline(points, angle):
    """Metres under the crown where the hair starts, at this angle from the nose; points are (angle, metres)."""
    for (a, high), (b, low) in zip(points, points[1:]):
        if abs(angle) <= b:
            return high + (low - high) * (abs(angle) - a) / (b - a)
    return points[-1][1]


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


def hide(edit, scalp, sink=0.0):
    """Drop what a hat covers; long faces that stay behind its rim are bent inwards by sink metres, away from the wool."""
    def covered(vertex):
        return vertex.co.z > scalp.rim(math.atan2(vertex.co.x, scalp.skull.y - vertex.co.y)) + 0.014
    for vertex in [v for v in edit.verts if sink and covered(v)]:
        vertex.co += (scalp.centre - vertex.co).normalized() * sink
    bmesh.ops.delete(edit, geom=[f for f in edit.faces if all(covered(v) for v in f.verts)], context="FACES")
    bmesh.ops.delete(edit, geom=[v for v in edit.verts if not v.link_faces], context="VERTS")
