"""How a garment hangs: spanning hollows, and moving as one piece round both legs."""
import math

import numpy as np

from garment_mesh import ramp

MIDDLE = 0.11  # from the middle to where cloth follows one leg only
BOXY = 0.6  # below 1 the sides reach the width of the hips sooner than along a straight line
CHEST_BACK, CHEST_ABOVE, CHEST_HALF = 0.03, 0.03, 0.19


def drape(edit, axis_y, belongs, strength, sides):
    """Let cloth span hollows: pull torso vertices out to the convex outline of their height. strength(z) in 0..1.
    sides: (top, bottom, share, below) the outline also spans the waist between these heights, all the way with share 1,
    and is wide enough at the bottom for the points below."""
    points = [v for v in edit.verts if belongs(v)]
    ways = np.radians(np.arange(0, 360, 5))
    ways = np.stack([np.sin(ways), -np.cos(ways)], axis=1)
    flat = np.array([(v.co.x, v.co.y - axis_y) for v in points])
    heights = np.array([v.co.z for v in points])
    around = lambda z: (flat[np.abs(heights - z) < 0.02] @ ways.T).max(axis=0)
    top, bottom, share, below = sides
    chest = around(top)
    hips = np.maximum(around(bottom + 0.01), (np.array([(co.x, co.y - axis_y) for co in below]) @ ways.T).max(axis=0))
    support = {}
    for vertex, (x, y) in zip(points, flat):
        slot = round(vertex.co.z / 0.01)
        if slot not in support:
            down = min(1.0, max(0.0, (top - slot * 0.01) / (top - bottom)))
            own = around(slot * 0.01)
            support[slot] = own + np.maximum(chest + (hips - chest) * down ** BOXY - own, 0) * (share if down > 0 else 0)
        reach = math.hypot(x, y)
        facing = ways @ np.array([x, y]) / max(reach, 1e-6)
        ahead = facing > 0.2
        outline = (support[slot][ahead] / facing[ahead]).min()
        grow = 1 + (outline / max(reach, 1e-6) - 1) * strength(vertex.co.z)
        vertex.co.x *= grow
        vertex.co.y = axis_y + (vertex.co.y - axis_y) * grow


def flatten_front(edit, person):
    """A padded coat does not follow the chest: pushes its front back so that it falls straight from the collarbone."""
    middle, chest = person.joint("spine_02").y, person.joint("spine_03").z
    for vertex in edit.verts:
        co = vertex.co
        if co.y < middle and abs(co.x) < CHEST_HALF:
            near = math.exp(-(((co.z - chest - CHEST_ABOVE) / 0.095) ** 2)) * (1 - ramp(abs(co.x), CHEST_HALF - 0.05, CHEST_HALF))
            co.y += CHEST_BACK * near * ramp(middle - co.y, 0.02, 0.1)


def join_legs(edit, person):
    """For cloth in one piece round both legs: below the hips the front hangs on the front hem bones and the back on the back ones,
    shared smoothly from side to side. Tops and skirts use the same rule, so a hem and the skirt under it move together."""
    deform = edit.verts.layers.deform.active
    groups = {g.name: g.index for g in person.basemesh.vertex_groups}
    joint = person.joint("thigh_l")
    start = joint.z + 0.06
    for vertex in edit.verts:
        if vertex.co.z > start:
            continue
        front = ramp(joint.y - vertex.co.y, -0.07, 0.05)
        left = ramp(vertex.co.x, -MIDDLE, MIDDLE)
        share = ramp(start - vertex.co.z, 0, 0.12)
        weights = vertex[deform]
        weights.clear()
        weights[groups["pelvis"]] = 1 - share
        for name, part in (("front_l", front * left), ("front_r", front * (1 - left)), ("back_l", (1 - front) * left), ("back_r", (1 - front) * (1 - left))):
            weights[groups["hem_" + name]] = share * part
