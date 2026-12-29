"""How a garment hangs: spanning hollows, and moving as one piece round both legs."""
import math

import numpy as np

from garment_mesh import ramp

CHEST_BACK, CHEST_ABOVE, CHEST_HALF = 0.03, 0.03, 0.19


def drape(edit, axis_y, belongs, strength):
    """Let cloth span hollows: pull torso vertices out to the convex outline of their height. strength(z) in 0..1."""
    points = [v for v in edit.verts if belongs(v)]
    ways = np.radians(np.arange(0, 360, 5))
    ways = np.stack([np.sin(ways), -np.cos(ways)], axis=1)
    flat = np.array([(v.co.x, v.co.y - axis_y) for v in points])
    heights = np.array([v.co.z for v in points])
    support = {}
    for vertex, (x, y) in zip(points, flat):
        slot = round(vertex.co.z / 0.01)
        if slot not in support:
            band = np.abs(heights - slot * 0.01) < 0.02
            support[slot] = (flat[band] @ ways.T).max(axis=0)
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
    """For cloth in one piece round both legs: below the hips, share the thighs' pull smoothly from side to side.
    The front goes all the way with a raised thigh, the back a little less.

    Tops and skirts use the same rule, so a hem and the skirt under it move together."""
    deform = edit.verts.layers.deform.active
    groups = {g.name: g.index for g in person.basemesh.vertex_groups}
    left, right, hips = groups["thigh_l"], groups["thigh_r"], groups["pelvis"]
    joint = person.joint("thigh_l")
    width = 0.22
    for vertex in edit.verts:
        front = ramp(joint.y - vertex.co.y, -0.03, 0.06)
        start = joint.z + 0.04 + 0.02 * front
        if vertex.co.z > start:
            continue
        side = max(0.0, min(1.0, vertex.co.x / width + 0.5))
        side = side * side * (3 - 2 * side)
        share = (0.75 + 0.25 * front) * ramp(start - vertex.co.z, 0, 0.12)
        weights = vertex[deform]
        weights.clear()
        weights[left], weights[right], weights[hips] = share * side, share * (1 - side), 1 - share
