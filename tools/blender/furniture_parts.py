"""Shared Victorian furniture pieces in Unity space: turned legs, framed panels, cushions, mouldings.

Every helper returns a list of parts (or one part) built from `unity_space`, so callers can add them to a prop.
"""
import math

import bmesh

import blender_shapes as bs
import unity_space as us

WOOD = "wood_dark"
GILT = "brass"
IRON = "metal_old"


def legs(size, height, half_x, half_z, spec=WOOD):
    """Four square legs, for plain work furniture."""
    return [us.box(f"Leg{i}", (size, height, size), (sx * half_x, height / 2, sz * half_z), spec)
            for i, (sx, sz) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1)))]


def turned_leg(name, x, z, height, radius, spec=WOOD, foot=True):
    """A lathe-turned leg: tapered shaft, two beads and a vase near the top, a small bun foot."""
    parts = [
        us.cone(f"{name}Shaft", radius * 0.7, radius, height * 0.72, (x, height * 0.04 + height * 0.36, z), spec, segments=12),
        us.ball(f"{name}Vase", radius * 1.35, (x, height * 0.8, z), spec, scale=(1.0, 1.5, 1.0), segments=(12, 6)),
        us.rod(f"{name}Block", radius * 1.1, height * 0.12, (x, height * 0.94, z), spec, segments=12),
        us.ball(f"{name}Bead", radius * 1.2, (x, height * 0.7, z), spec, scale=(1.0, 0.45, 1.0), segments=(12, 5)),
    ]
    if foot:
        parts.append(us.ball(f"{name}Foot", radius * 1.1, (x, radius * 0.6, z), spec, scale=(1.0, 0.6, 1.0), segments=(12, 5)))
    return parts


def four_legs(name, height, half_x, half_z, radius, spec=WOOD):
    return [part for i, (sx, sz) in enumerate(((-1, -1), (1, -1), (-1, 1), (1, 1)))
            for part in turned_leg(f"{name}{i}", sx * half_x, sz * half_z, height, radius, spec)]


def panel(name, size, center, spec=WOOD, frame=0.05, raised=0.012):
    """A frame-and-panel face on the XY plane facing +Z: a flat board with a raised field and moulded rails."""
    w, h, d = size
    x, y, z = center
    return [
        us.box(f"{name}Board", (w, h, d), center, spec, bevel=0.004),
        us.box(f"{name}Field", (w - 2 * frame, h - 2 * frame, raised), (x, y, z + d / 2 + raised / 2), spec, bevel=raised * 0.6),
    ]


def cushion(name, size, center, spec, puff=0.35):
    """A stuffed seat or back: a box with deeply rounded edges."""
    return us.box(name, size, center, spec, bevel=min(size) * puff)


def moulding(name, length, center, spec=WOOD, depth=0.03, height=0.04, axis="x"):
    """A cornice or skirting strip: a stepped pair of boxes along `axis`."""
    x, y, z = center
    if axis == "x":
        big, small = (length, height, depth), (length - 0.01, height * 0.5, depth + 0.012)
    else:
        big, small = (depth, height, length), (depth + 0.012, height * 0.5, length - 0.01)
    return [us.box(f"{name}A", big, center, spec, bevel=0.006), us.box(f"{name}B", small, (x, y + height * 0.3, z), spec, bevel=0.005)]


def knob(name, center, spec=GILT, radius=0.012):
    return us.ball(name, radius, center, spec, scale=(1.0, 1.0, 0.8), segments=(10, 6))


def loft(name, rings, center, spec, segments=32, power=4.0, smooth=True):
    """A shell through superellipse rings (half_x, half_z, y) in order, bottom ring capped: a bath, a basin, a pot.

    `power` 2 gives ellipses, higher values squarer rings with round corners.
    """
    bm = bmesh.new()
    loops = []
    for half_x, half_z, y in rings:
        loop = []
        for k in range(segments):
            angle = math.tau * k / segments
            c, s = math.cos(angle), math.sin(angle)
            x = half_x * math.copysign(abs(c) ** (2 / power), c)
            z = half_z * math.copysign(abs(s) ** (2 / power), s)
            loop.append(bm.verts.new(us.point(x, y, z)))
        loops.append(loop)
    for lower, upper in zip(loops, loops[1:]):
        for k in range(segments):
            bm.faces.new((lower[k], lower[(k + 1) % segments], upper[(k + 1) % segments], upper[k]))
    bm.faces.new(list(reversed(loops[0])))
    bm.faces.new(loops[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bs._finish(name, bm, us.point(*center), spec, (0.0, 0.0, 0.0), smooth, 0.25)
