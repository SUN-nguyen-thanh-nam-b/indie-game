"""Jackets and sweaters: one Cut each, so that people can be told apart by their outline."""
from mathutils import Vector

import garment_mesh as gm
import yoke_seams
from top_block import Cut, Top

UP = Vector((0, 0, 1))
LINED = 0.16  # above the hip joints
YOKE = 0.14  # above the chest joint: level with the armpits


def steps(start, end, count):
    return [start + (end - start) * i / count for i in range(count + 1)]


def stand_collar(top, height, material, flare=1.04):
    """A stand-up collar, doubled over so its inside shows cloth."""
    def shape(edit, ring):
        rise = [(0.93, UP * 0.010), (flare, UP * (height * 0.5)), (1.03, UP * (height * 0.5)), (0.95, UP * 0.004), (0.93, UP * -height * 0.5), (0.95, UP * -height * 0.5)]
        for face in gm.roll(edit, ring, rise):
            face.material_index = material
    return shape


def parka(person, body, yoke, trim):
    top = Top(person, Cut(straight=0.9, shoulders=0.014, hips=0.031), body, trim, yoke)
    top.finish_openings(stand_collar(top, 0.062, 2))
    top.line(1, top.hip + LINED)
    chest = person.joint("spine_03").z + YOKE
    yoke_seams.split(top.edit, person, chest, top.yoke)
    hem, throat = top.hem - 0.04, top.neck.z + 0.015
    top.strip(steps(-0.019, 0.019, 4), steps(throat, hem, 34), 0.007, 1)
    for sign in (1, -1):
        xs = steps(sign * 0.062, sign * 0.150, 5)
        top.strip(xs, steps(top.hip + 0.085, top.hip - 0.035, 5), 0.008, 0, close=(False, False))
        top.strip(steps(sign * 0.058, sign * 0.154, 5), steps(top.hip + 0.108, top.hip + 0.068, 3), 0.017, top.yoke, close=(False, False), stiff=True)
    return top.done()


def cable_sweater(person, wool, rib):
    top = Top(person, Cut(ease=0.018, folds=0.009, triangles=3300, grip=0.97), wool, rib)
    def polo(edit, ring):
        rise = [(0.90, UP * 0.012), (0.93, UP * 0.045), (1.08, UP * 0.006), (1.12, UP * -0.030), (1.02, UP * -0.004), (0.92, UP * 0.02)]
        for face in gm.roll(edit, ring, rise):
            face.material_index = 1
    top.finish_openings(polo)
    top.line(1, top.hip + LINED)
    return top.done()


TOPS = {
    "top_parka": lambda p: parka(p, "chr_shell_wearer", "chr_shell_navy", "chr_rib_charcoal"),
    "top_sweater_cable": lambda p: cable_sweater(p, "chr_cable_wearer", "chr_rib_wearer"),
}
