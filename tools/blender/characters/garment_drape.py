"""How a garment hangs: spanning hollows, and moving as one piece round both legs."""
import math

import numpy as np

from garment_mesh import ramp

MIDDLE = 0.08  # from the middle to where cloth follows one leg only
LOOSE = 0.10  # above the hip joints: cloth below this goes along with the legs
BOXY = 0.6  # below 1 the sides reach the width of the hips sooner than along a straight line
CHEST_BACK, CHEST_BELOW, CHEST_HALF = {"f": 0.03, "m": 0.008}, 0.188, 0.19  # below the shoulder joints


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
    middle, chest = person.joint("spine_02").y, person.joint("upperarm_l").z - CHEST_BELOW
    for vertex in edit.verts:
        co = vertex.co
        if co.y < middle and abs(co.x) < CHEST_HALF:
            near = math.exp(-(((co.z - chest) / 0.095) ** 2)) * (1 - ramp(abs(co.x), CHEST_HALF - 0.05, CHEST_HALF))
            co.y += CHEST_BACK[person.build] * near * ramp(middle - co.y, 0.02, 0.1)


def join_legs(edit, person, middle=MIDDLE, gentle=0.0):
    """For cloth in one piece round both legs: below the hips the front hangs on the front hem bones and the back on the back ones,
    shared smoothly from side to side within middle. gentle: how much higher up the front starts to follow, and how much longer it takes."""
    deform = edit.verts.layers.deform.active
    groups = {g.name: g.index for g in person.basemesh.vertex_groups}
    arms = {index for name, index in groups.items() if name.startswith(("upperarm", "lowerarm", "hand"))}
    joint = person.joint("thigh_l")
    for vertex in edit.verts:
        if sum(vertex[deform].get(arm, 0) for arm in arms) > 0.1:
            continue
        front = ramp(joint.y - vertex.co.y, -0.07, 0.05)
        start = joint.z + LOOSE + gentle * front
        if vertex.co.z > start:
            continue
        left = ramp(vertex.co.x, -middle, middle)
        share = ramp(start - vertex.co.z, 0, 0.12 + gentle * front)
        weights = vertex[deform]
        held = {groups["pelvis"]: 1.0} if vertex.co.z < joint.z + LOOSE else dict(weights.items())
        weights.clear()
        for bone, hold in held.items():
            weights[bone] = hold * (1 - share)
        for name, part in (("front_l", front * left), ("front_r", front * (1 - left)), ("back_l", (1 - front) * left), ("back_r", (1 - front) * (1 - left))):
            weights[groups["hem_" + name]] = share * part


def share_hold(edit, centre, reach, times):
    """Near this point every bone hands its hold on the cloth over to its neighbours little by little: less so towards the
    rim. Otherwise cloth under a raised arm is pinched into a star."""
    deform = edit.verts.layers.deform.active
    near = {v: 1 - ramp((v.co - centre).length, reach * 0.5, reach) for v in edit.verts if (v.co - centre).length < reach}
    for _ in range(times):
        after = {}
        for vertex, share in near.items():
            beside = [e.other_vert(vertex)[deform] for e in vertex.link_edges]
            bones = set(vertex[deform].keys()).union(*(weights.keys() for weights in beside))
            mean = {bone: sum(weights.get(bone, 0) for weights in beside) / len(beside) for bone in bones}
            after[vertex] = {bone: vertex[deform].get(bone, 0) * (1 - share / 2) + mean[bone] * share / 2 for bone in bones}
        for vertex, weights in after.items():
            held = vertex[deform]
            held.clear()
            for bone, weight in weights.items():
                held[bone] = weight
