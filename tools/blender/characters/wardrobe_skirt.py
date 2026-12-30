"""Skirts: wool that hangs in strands. Above ANCHOR it goes along with the hem of the top over it; below, every strand is a
row of bones that the game lets fall over legs and floor (HangingSkirt.cs)."""
import math

import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

import garment_drape
import garment_lining
import garment_mesh as gm
from limb_frames import LimbFrames, lay_fabric
from outfit_materials import tile
from top_block import GENTLE, MIDDLE
from wardrobe_bottoms import LEGS, UP, WAIST, join

LINING = 0.004  # behind the wool
SLIM = 0.014  # hips and thighs under the wool are so much thinner, so that a lifted one stays under it
COLUMNS, ROWS = 12, 4  # strands round the hips, the first in front; bones down each of them
ANCHOR = 0.13  # below the hip joints: as far down as tops reach, so that the wool under them moves like them


def skirt(person, cloth, tights, length=0.46, flare=0.2):
    """An A-line skirt with soft flutes and an inside, shut at the waist, and tights up into it."""
    hip, foot = person.joint("thigh_l").z, person.joint("foot_l").z
    top, hem = hip + WAIST, hip + WAIST - length
    frames = LimbFrames(person, torso_bones=("thigh", "calf"))
    edit = gm.cut(person, "helper-skirt", (), [(UP * top, -UP), (UP * hem, UP)], lambda co: 0.004 + 0.012 * gm.ramp(top - co.z, 0.16, 0.24), smooth=6)
    gm.refine(edit, 1)
    axis = person.joint("pelvis").y
    for vertex in edit.verts:
        down = gm.ramp(top - vertex.co.z, 0.15, length)
        angle = math.atan2(vertex.co.x, vertex.co.y - axis)
        flute = 1 + down * (flare + 0.035 * math.sin(angle * 9 + 0.6 * math.sin(angle * 2)))
        vertex.co.x *= flute
        vertex.co.y = axis + (vertex.co.y - axis) * flute
    garment_drape.join_legs(edit, person, MIDDLE, GENTLE)
    edit = gm.lighten(edit, 1600)
    low = min(gm.openings(edit), key=lambda opening: opening[0].z)[1]
    gm.level(low, UP * hem, UP)
    surface = BVHTree.FromBMesh(edit)
    gm.roll(edit, low, [(0.995, UP * -0.010), (0.97, UP * 0.002), (0.90, UP * 0.05)])
    lining = garment_lining.line(edit, [f for f in edit.faces if f.calc_center_median().z > hem + 0.01], 0, LINING)
    garment_lining.lid(edit, [f for f in lining if f.calc_center_median().z > hem + 0.1], 1, person.basemesh.vertex_groups["pelvis"].index)
    hang_in_strands(edit, person, surface, Vector((0, axis, 0)), hip - ANCHOR, hem)

    knee = person.joint("calf_l").z
    legs = gm.cut(person, "helper-tights", LEGS, [(UP * top, -UP), (UP * (foot + 0.02), UP)],
        lambda co: 0.004 - SLIM * gm.ramp(co.z, knee + 0.02, knee + 0.12), smooth=1)
    legs = gm.lighten(legs, 1070)
    edit = join(edit, legs, 1)
    frames.bind(edit)
    lay_fabric(edit, frames, lambda index: tile((cloth, tights)[index]))
    return edit, [cloth, tights]


def hang_in_strands(edit, person, surface, axis, top, hem):
    """Below top every point is held by the four bones round it."""
    step = (top - hem) / (ROWS - 1)
    spots = {}
    for column in range(COLUMNS):
        angle = 2 * math.pi * column / COLUMNS
        way = Vector((math.sin(angle), -math.cos(angle), 0))
        for row in range(ROWS):
            height = max(top - row * step, hem + 0.002)
            spots[f"skirt_{column:02}_{row}"] = surface.ray_cast(axis + UP * height + way, -way)[0]
    groups = person.add_hip_bones(spots)
    deform = edit.verts.layers.deform.active
    for vertex in edit.verts:
        if vertex.co.z >= top:
            continue
        round_ = math.atan2(vertex.co.x, -(vertex.co.y - axis.y)) / (2 * math.pi) * COLUMNS % COLUMNS
        down = min((top - vertex.co.z) / step, ROWS - 1.001)
        (column, aside), (row, below) = (divmod(value, 1) for value in (round_, down))
        weights = vertex[deform]
        weights.clear()
        for right, share in ((0, 1 - aside), (1, aside)):
            for lower, part in ((0, 1 - below), (1, below)):
                if share * part > 0:
                    weights[groups[f"skirt_{int(column + right) % COLUMNS:02}_{int(row) + lower}"]] = share * part


SKIRTS = {"bottom_skirt_wool": lambda p: skirt(p, "chr_wool_grey", "chr_knit_black")}
