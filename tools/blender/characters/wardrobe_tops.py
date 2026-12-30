"""Jackets and sweaters: one Cut each, so that people can be told apart by their outline."""
import bmesh
from mathutils import Vector

import garment_mesh as gm
import garment_quilting
import top_details
import yoke_seams
from top_block import LINED, Top
from top_cut import Cut

UP = Vector((0, 0, 1))
YOKE = 0.078  # below the shoulder joints: level with the armpits


def steps(start, end, count):
    return [start + (end - start) * i / count for i in range(count + 1)]


def pocket(top, x, z, wide, tall, flap, edge=None, bag=0.008, lid=0.017):
    """A bag of the coat's own cloth under a flap; x is its middle, z its upper end. edge: the flap is bound with this below.
    bag, lid: how far each stands off what lies under it."""
    top.strip(steps(x - wide / 2, x + wide / 2, 5), steps(z, z - tall, 5), bag, 0, close=(False, False))
    across, down = steps(x - wide / 2 - 0.004, x + wide / 2 + 0.004, 5), steps(z + 0.023, z - 0.017, 3)
    faces = top.strip(across, down + [z - 0.026] * bool(edge), lid, flap, close=(False, False), stiff=0.6)
    if edge:
        bound = faces[-2 * (len(across) + 1):]
        for face in bound:
            face.material_index = edge
        gm.keep(top.edit, bound)


def refine(top, half, zs):
    """Cut the front finely here, so that a long strip on it bends the way the cloth does."""
    near = lambda: [f for f in top.edit.faces if abs((c := f.calc_center_median()).x) < 2.5 * half and c.y < top.frames.torso.y and zs[-1] - 0.02 < c.z < zs[0] + 0.02]
    for z in zs:
        gm.clip(top.edit, UP * z, UP, faces=near())
    bmesh.ops.remove_doubles(top.edit, verts=list({v for f in near() for v in f.verts}), dist=0.004)


def zipper(top, throat, half=0.019, height=0.007, material=1, fine=False):
    """fine: cuts the cloth below as finely as the zip, where it is too coarse to bend alike."""
    if fine:
        refine(top, half, steps(throat, top.hem, 24))
    top.strip(steps(-half, half, 4), steps(throat, top.hem - 0.04, 34), height, material)


def parka(person, body, yoke, trim):
    top = Top(person, Cut(straight=0.9, shoulders=0.014, hips=0.031, triangles=2400), body, trim, yoke)
    top.finish_openings(top_details.stand_collar(0.062, 2))
    top.line(1, top.hip + LINED)
    yoke_seams.split(top.edit, person, person.joint("upperarm_l").z - YOKE, top.yoke)
    zipper(top, top.neck.z + 0.015)
    for sign in (1, -1):
        pocket(top, sign * 0.106, top.hip + 0.085, 0.088, 0.120, top.yoke)
    return top.done()


def boxy_jacket(person, body, collar, trim):
    """Short and square, gathered at the waist, with a wide collar laid down over the shoulders."""
    top = Top(person, Cut(ease=0.032, shoulders=0.024, hips=0.052, hem=-0.045, straight=1.0, grip=0.90, folds=0.007, triangles=2300), body, trim, collar)
    top.finish_openings(top_details.flat_collar(2, 1, top.neck, top.neck.z))
    top.line(1, top.hip + LINED)
    top_details.elbow_patches(top, 1)
    zipper(top, top.neck.z - 0.058, half=0.013, fine=True)
    for sign in (1, -1):
        pocket(top, sign * 0.092, person.joint("upperarm_l").z - 0.105, 0.092, 0.100, 0, edge=2, bag=0.005, lid=0.009)
    return top.done()


def puffer(person, shell, lining, trim):
    """Down in rows, wide in the shoulders, with a high lined collar."""
    top = Top(person, Cut(ease=0.040, shoulders=0.032, hips=0.044, hem=-0.060, straight=1.0, grip=0.90, folds=0.004, triangles=1500), shell, trim, lining)
    top.finish_openings(top_details.lined_collar(0.066, 0, 2))
    top.line(1, top.hip + LINED)
    garment_quilting.quilt(top, every=0.070, puff=0.014, sunk=0.003)
    zipper(top, top.neck.z + 0.040, half=0.012, height=0.010)
    return top.done()


def long_coat(person, wool, turned, buttons):
    """Straight down to the middle of the thighs, buttoned in two rows under a wide collar."""
    top = Top(person, Cut(ease=0.026, shoulders=0.012, hips=0.031, hem=-0.200, straight=0.7, grip=0.97, folds=0.010, triangles=2300), wool, turned, buttons)
    top.finish_openings(top_details.flat_collar(1, 1, top.neck, top.neck.z, stand=0.3))
    top.line(1, top.hip + LINED)
    top.strip(steps(0.052, 0.062, 2), steps(top.neck.z - 0.060, top.hem - 0.030, 30), 0.005, 0)
    chest = person.joint("upperarm_l").z
    for x in (0.045, -0.045):
        for z in steps(chest - 0.085, top.hip + 0.060, 3):
            top_details.button(top, x, z, 2)
    for sign in (1, -1):
        top.plain += top.strip(steps(sign * 0.090, sign * 0.165, 4), steps(top.hip + 0.040, top.hip - 0.012, 3), 0.010, 1, close=(False, False), stiff=1.0)
    top.plain += top.strip(steps(-0.105, 0.105, 7), steps(top.hip + 0.165, top.hip + 0.120, 2), 0.008, 1, front=False, close=(False, False))
    for x in (0.085, -0.085):
        top_details.button(top, x, top.hip + 0.1425, 2, half=0.011, front=False)
    return top.done()


def cable_sweater(person, wool, rib):
    """hips: a man's thigh is thicker, and presses through beside the fold of the hem when he runs."""
    top = Top(person, Cut(ease=0.018, hips={"f": 0.034, "m": 0.046}[person.build], folds=0.009, triangles=3200, grip=0.97), wool, rib)
    rise = [(0.90, UP * 0.012), (0.95, UP * 0.024), (0.98, UP * 0.022), (0.95, UP * 0.004), (0.95, UP * -0.022), (0.97, UP * -0.046)]
    top.finish_openings(top_details.rolled(rise, [1] * len(rise)))
    top.set_in_sleeves()
    top.line(1, top.hip + LINED)
    return top.done()


def heavy_sweater(person, wool, rib, patches):
    """Slack over a tight band at the hips, with a low neck and patches where a rucksack and a workbench wear it through."""
    top = Top(person, Cut(ease=0.034, shoulders=0.012, hips=0.042, hem=-0.050, straight=1.0, grip=0.90, folds=0.014, triangles=2600), wool, rib, patches)
    rise = [(0.93, UP * 0.010), (0.97, UP * 0.015), (0.98, UP * 0.014), (0.95, UP * 0.004), (0.95, UP * -0.014), (0.97, UP * -0.035)]
    top.finish_openings(top_details.rolled(rise, [1] * len(rise)))
    top.set_in_sleeves()
    top.line(1, top.hip + LINED)
    top_details.elbow_patches(top, 2)
    top_details.shoulder_patches(top, 2)
    return top.done()


TOPS = {
    "top_parka": lambda p: parka(p, "chr_shell_wearer", "chr_shell_navy", "chr_rib_charcoal"),
    "top_sweater_cable": lambda p: cable_sweater(p, "chr_cable_wearer", "chr_rib_wearer"),
    "top_jacket_boxy": lambda p: boxy_jacket(p, "chr_canvas_wearer", "chr_corduroy_sand", "chr_rib_brown"),
    "top_puffer": lambda p: puffer(p, "chr_puff_wearer", "chr_fleece_cream", "chr_rib_grey"),
    "top_coat_long": lambda p: long_coat(p, "chr_wool_wearer", "chr_wool_wearer_dark", "chr_hide_dark"),
    "top_sweater_heavy": lambda p: heavy_sweater(p, "chr_chunky_wearer", "chr_rib_wearer", "chr_canvas_brown"),
}
