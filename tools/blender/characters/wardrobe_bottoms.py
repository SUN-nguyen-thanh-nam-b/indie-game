"""Trousers and boots, cut from MPFB's helper meshes. Waistbands sit high under every top's hem."""
import math

import bmesh
import bpy
from mathutils import Vector

import garment_mesh as gm
import garment_patches
from limb_frames import LimbFrames, lay_box, lay_fabric
from outfit_materials import tile

UP = Vector((0, 0, 1))
WAIST = 0.03  # above the hip joints; tops hang to about 0.12 below them
LEGS = ("pelvis", "thigh", "calf", "spine")
LOW_BOOT, HIGH_BOOT = 0.13, 0.26  # shaft height above the ankle
LACED = -0.37, 0.17  # the lowest lace and the step to the next, as a share of the way from the ball of the foot to the ankle
BLOUSED = 0.029  # how far trousers tucked into boots stand off the leg just above them


def trousers(person, cloth, tucked, thigh=0.013, ankle=0.030, folds=0.011):
    hip, knee, foot = (person.joint(b).z for b in ("thigh_l", "calf_l", "foot_l"))
    boot = foot + HIGH_BOOT
    bottom = boot - 0.07 if tucked else foot + 0.035

    def ease(co):
        if tucked:
            loose = thigh + (BLOUSED - thigh) * gm.ramp(hip - co.z, 0.18, 0.34)
            return 0.005 + (loose - 0.005) * gm.ramp(co.z, boot, boot + 0.05)
        return thigh + (ankle - thigh) * gm.ramp(knee - co.z, -0.1, knee - foot)

    def crumple(region, along, co):
        if co.z > hip - 0.05 or (tucked and co.z < boot):
            return 0 if co.z > hip - 0.05 else 0.002
        near_knee = math.exp(-(((co.z - knee) / 0.07) ** 2))
        stack = math.exp(-(((co.z - (boot + 0.05 if tucked else foot + 0.09)) / 0.07) ** 2))
        return folds * (0.3 + 0.7 * near_knee + 0.9 * stack)

    frames = LimbFrames(person)
    edit = gm.cut(person, "helper-tights", LEGS, [(UP * (hip + WAIST), -UP), (UP * bottom, UP)], ease, smooth=4)
    gm.refine(edit, 1)
    gm.fold(edit, person, frames.bind(edit), crumple)
    edit = gm.lighten(edit, 2400)
    frames.bind(edit)
    if not tucked:
        for centre, ring in gm.openings(edit):
            if abs(centre.x) > 0.03:
                gm.level(ring, UP * bottom, UP)
                gm.roll(edit, ring, [(1.03, UP * -0.004), (1.0, UP * -0.018), (0.93, UP * 0.0), (0.97, UP * 0.05)])
    lay_fabric(edit, frames, lambda index: tile(cloth))
    return edit, [cloth]


def join(edit, other, material_index):
    """Add `other` to `edit` with its faces on another material."""
    for face in other.faces:
        face.material_index = material_index
    mesh = bpy.data.meshes.new("join")
    other.to_mesh(mesh)
    other.free()
    edit.from_mesh(mesh)
    bpy.data.meshes.remove(mesh)
    return edit


def outline(points, count=28):
    """The footprint as a ring of points: the farthest vertex in each direction, evened out."""
    centre = sum(points, Vector()) / len(points)
    reach = []
    for i in range(count):
        way = Vector((math.sin(2 * math.pi * i / count), -math.cos(2 * math.pi * i / count) * 1.0, 0))
        reach.append(max((p - centre).dot(way) for p in points))
    ring = []
    for i in range(count):
        a = 2 * math.pi * i / count
        way, turn = Vector((math.sin(a), -math.cos(a), 0)), 2 * math.pi / count
        slope = (reach[(i + 1) % count] - reach[i - 1]) / (2 * turn)
        ring.append(centre + way * reach[i] + Vector((math.cos(a), math.sin(a), 0)) * slope)
    return centre, ring


def sole(edit, side, material_index):
    """A rubber slab with a heel, following the footprint."""
    deform = edit.verts.layers.deform.active
    low = [v for v in edit.verts if v.co.x * side > 0 and v.co.z < 0.045]
    centre, ring = outline([Vector((v.co.x, v.co.y, 0)) for v in low])
    back = max(p.y for p in ring)
    levels = []
    for height, grow in ((0.030, -0.004), (0.028, 0.005), (0.004, 0.005), (0.0, 0.001)):
        line = []
        for p in ring:
            arch = 0.012 * math.exp(-(((p.y - back + 0.10) / 0.025) ** 2)) if height < 0.02 else 0
            vertex = edit.verts.new(p + (p - centre).normalized() * grow + UP * (height + arch))
            nearest = min(low, key=lambda v: (v.co - vertex.co).length)
            for bone, weight in nearest[deform].items():
                vertex[deform][bone] = weight
            line.append(vertex)
        levels.append(line)
    count = len(ring)
    faces = [edit.faces.new((a[i], a[(i + 1) % count], b[(i + 1) % count], b[i])) for a, b in zip(levels, levels[1:]) for i in range(count)]
    faces.append(edit.faces.new(levels[-1][::-1]))
    bmesh.ops.recalc_face_normals(edit, faces=faces)
    for face in faces:
        face.material_index = material_index
    return faces


def boots(person, upper, rubber, shaft, triangles, laces):
    foot = person.joint("foot_l").z
    top = foot + shaft

    def ease(co):
        if co.z > foot + 0.02:
            return 0.012 + 0.008 * gm.ramp(co.z, foot + 0.05, top)
        return 0.011
    edit = gm.cut(person, "helper-tights", ("foot", "ball", "calf"), [(UP * top, -UP)], ease, smooth=5)
    gm.refine(edit, 1)
    frames = LimbFrames(person).bind(edit)
    gm.fold(edit, person, frames, lambda region, along, co: 0.006 * math.exp(-(((co.z - foot - 0.03) / 0.045) ** 2)), spread=0.035)
    edit = gm.lighten(edit, triangles)
    frames.bind(edit)
    for vertex in edit.verts:
        vertex.co.z = max(vertex.co.z, 0.014)
    for _, ring in gm.openings(edit):
        gm.level(ring, UP * top, UP)
        gm.roll(edit, ring, [(1.05, UP * 0.004), (1.05, UP * 0.012), (0.93, UP * 0.004), (0.90, UP * -0.05)])
    if laces:
        tie(edit, person, laces)
    for side in (1, -1):
        sole(edit, side, 1)
    materials = [upper, rubber]
    lay_box(edit, edit.faces[:], lambda index: tile(materials[index]))
    return edit, materials


def tie(edit, person, rows):
    """Laces: short bars across the instep, down where trousers leave it free."""
    tree = garment_patches.surface(edit)
    ankle, ball = person.joint("foot_l"), person.joint("ball_l")
    for side in (1, -1):
        for i in range(rows):
            t = LACED[0] + LACED[1] * i
            spot = Vector((side * abs(ball.x + (ankle.x - ball.x) * t), ball.y + 0.02 + (ankle.y - ball.y - 0.03) * t, 0.10 + 0.09 * t))
            way = Vector((0, 0.5 + 0.5 * t, -1)).normalized()
            rays = [[(spot + Vector((x, 0, 0)) + Vector((0, d * way.z, -d * way.y)) * -1 - way * 0.2, way) for x in (-0.020, -0.010, 0, 0.010, 0.020)] for d in (-0.005, 0, 0.005)]
            for face in garment_patches.lay_on(edit, tree, rays, 0.005):
                face.material_index = 1


BOTTOMS = {
    "bottom_jeans": lambda p: trousers(p, "chr_denim_blue", False, ankle=0.030 if p.build == "f" else 0.038),
    "bottom_jeans:tucked": lambda p: trousers(p, "chr_denim_blue", True),
    "bottom_trousers_olive": lambda p: trousers(p, "chr_canvas_olive", False, thigh=0.015, ankle=0.036, folds=0.009),
    "bottom_trousers_olive:tucked": lambda p: trousers(p, "chr_canvas_olive", True, thigh=0.015, folds=0.009),
    "bottom_corduroy": lambda p: trousers(p, "chr_corduroy_umber", False, thigh=0.017, ankle=0.036, folds=0.008),
    "bottom_corduroy:tucked": lambda p: trousers(p, "chr_corduroy_umber", True, thigh=0.017, folds=0.008),
    "shoes_low_boots": lambda p: boots(p, "chr_hide_tan", "chr_rubber_black", LOW_BOOT, 1500, 4),
    "shoes_high_boots": lambda p: boots(p, "chr_hide_dark", "chr_rubber_black", HIGH_BOOT, 1900, 0),
}
