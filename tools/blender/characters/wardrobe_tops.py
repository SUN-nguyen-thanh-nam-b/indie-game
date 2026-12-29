"""Jackets and sweaters, cut from MPFB's tights. Every top ends at the same hem so it covers every waistband."""
import math

import bmesh
from mathutils import Vector

import garment_drape
import garment_mesh as gm
import yoke_seams
from limb_frames import LimbFrames, lay_fabric
from outfit_materials import tile

UP = Vector((0, 0, 1))
BONES = ("spine", "clavicle", "upperarm", "lowerarm", "pelvis", "thigh", "neck")
HEM = -0.075  # below the hip joints
FORK = 0.03  # above the hip joints: the cut stays above the fork of the legs, the skirt of the coat is added on
LINED = 0.16  # above the hip joints


def bump(value, centre, width):
    return math.exp(-(((value - centre) / width) ** 2))


class Top:
    """body, yoke, trim, lining: material names. ease: how far the cloth stands off the body."""

    def __init__(self, person, body, trim, yoke=None, lining=None, ease=0.024, folds=0.012, triangles=3400, hem_grip=0.96, hang=0.6):
        self.person, self.ease, self.folds, self.hem_grip, self.hang = person, ease, folds, hem_grip, hang
        self.materials = [body, trim] + [m for m in (yoke, lining) if m]
        self.yoke = self.materials.index(yoke) if yoke else 0
        self.hip = person.joint("thigh_l").z
        self.neck = person.joint("neck_01")
        self.frames = LimbFrames(person, torso_bones=("thigh",))
        self.edit = gm.cut(person, "helper-tights", BONES, self._planes(), self._ease, smooth=6)
        garment_drape.flatten_front(self.edit, person)
        self._hang_from_chest()
        self._lengthen()
        gm.refine(self.edit, 2)
        gm.fold(self.edit, person, self.frames.bind(self.edit), self._folds)
        self.edit = gm.lighten(self.edit, triangles)
        self.frames.bind(self.edit)

    def _wrist(self, side):
        hand, elbow = self.person.joint(f"hand_{side}"), self.person.joint(f"lowerarm_{side}")
        return hand, (elbow - hand).normalized()

    def _planes(self):
        planes = [(Vector((0, 0, self.hip + FORK)), UP), (self.neck, Vector((0, 0.35, -1)))]
        for side in "lr":
            hand, inward = self._wrist(side)
            planes.append((hand + inward * 0.03, inward))
        return planes

    def _ease(self, co):
        """Looser round the hips, so the hem clears trousers and skirts."""
        low = max(0.0, min(1.0, (self.hip + 0.16 - co.z) / 0.2)) if abs(co.x) < 0.25 else 0
        shoulder = self.person.joint("upperarm_l")
        near_shoulder = bump((co - Vector((math.copysign(shoulder.x, co.x), shoulder.y, shoulder.z))).length, 0, 0.13)
        waist = bump(co.z, self.person.joint("spine_01").z + 0.03, 0.10) if abs(co.x) < 0.25 else 0
        return self.ease * (1 - 0.55 * near_shoulder + 0.5 * self.hang * waist) + (0.040 - min(self.ease, 0.034)) * low

    def _hang_from_chest(self):
        self.frames.bind(self.edit)
        shoulder, chest = self.person.joint("upperarm_l").z, self.person.joint("spine_03").z
        torso = {v for v in self.edit.verts if self.frames.locate(v)[0] == "torso" and v.co.z < shoulder}
        fade = lambda z: self.hang * max(0.0, min(1.0, (shoulder - z) / (shoulder - chest)))
        garment_drape.drape(self.edit, self.frames.torso.y, torso.__contains__, fade)

    def _lengthen(self):
        """Carry the cloth on down past the hips, as one tube round both legs."""
        ring = min(gm.openings(self.edit), key=lambda opening: opening[0].z)[1]
        gm.level(ring, Vector((0, 0, self.hip + FORK)), UP)
        drop = (FORK - HEM) / 4
        gm.roll(self.edit, ring, [(1.022, UP * -drop)] * 4)
        garment_drape.join_legs(self.edit, self.person)

    def _folds(self, region, along, co):
        if region == "torso":
            waist = self.person.joint("spine_01").z
            still = min(1.0, max(0.0, (co.z - self.hip - HEM) / 0.05))
            flat = 1 - bump(co.x, 0, 0.05) if co.y < self.frames.torso.y else 1
            return self.folds * still * flat * (0.25 + 0.6 * bump(co.z, waist, 0.09))
        elbow = (self.person.joint("lowerarm_l") - self.person.joint("upperarm_l")).length
        return self.folds * (0.35 + 0.9 * bump(along, elbow, 0.07) + 0.6 * bump(along, 2 * elbow - 0.06, 0.05))

    def finish_openings(self, collar):
        """Ribbed hem and cuffs that fold back inside; collar(edit, ring) shapes the neck."""
        trim = []
        for centre, ring in gm.openings(self.edit):
            if abs(centre.x) > 0.1:
                hand, inward = self._wrist("l" if centre.x > 0 else "r")
                gm.level(ring, hand + inward * 0.03, inward)
                out = -inward
                trim += gm.roll(self.edit, ring, [(0.86, out * 0.004), (0.98, out * 0.022), (0.97, out * 0.022), (0.82, out * 0.002), (0.95, -out * 0.03)])
            elif centre.z < self.neck.z - 0.2:
                gm.level(ring, Vector((0, 0, self.hip + HEM)), UP)
                trim += gm.roll(self.edit, ring, [(self.hem_grip, UP * -0.004), (1.0, UP * -0.022), (0.995, UP * -0.022), (0.95, UP * 0.002), (1.0, UP * 0.05)])
            else:
                collar(self.edit, ring)
        for face in trim:
            face.material_index = 1

    def line(self, material, height):
        """The inside of the cloth from the hem up to this height, or the hem floats when someone looks up at it."""
        hem = self.hip + HEM
        inside = [f for f in self.edit.faces if f.material_index == 0 and hem - 0.01 < f.calc_center_median().z < height
                  and yoke_seams.sleeve(self.person, f.calc_center_median()) is None]
        made = bmesh.ops.duplicate(self.edit, geom=inside)["geom"]
        faces = [g for g in made if isinstance(g, bmesh.types.BMFace)]
        bmesh.ops.reverse_faces(self.edit, faces=faces)
        for face in faces:
            face.material_index = material
        self.edit.normal_update()
        for vertex in {v for f in faces for v in f.verts}:
            vertex.co += vertex.normal * 0.004

    def strip(self, xs, zs, height, material, front=True, close=(True, False)):
        """A patch laid on the front between these x and z lines."""
        y = -1.0 if front else 1.0
        rays = [[(Vector((x, y, z)), Vector((0, -y, 0))) for x in xs] for z in zs]
        faces = gm.lay_on(self.edit, gm.surface(self.edit), rays, height, close)
        for face in faces:
            face.material_index = material
        return faces

    def done(self):
        size = lambda index: tile(self.materials[index])
        lay_fabric(self.edit, self.frames, size)
        return self.edit, self.materials


def steps(start, end, count):
    return [start + (end - start) * i / count for i in range(count + 1)]


def stand_collar(top, height, material, flare=1.04):
    """A stand-up collar, doubled over so its inside shows cloth."""
    def shape(edit, ring):
        rise = [(0.93, UP * 0.010), (flare, UP * (height * 0.5)), (1.03, UP * (height * 0.5)), (0.95, UP * 0.004), (0.93, UP * -height * 0.5), (0.95, UP * -height * 0.5)]
        for face in gm.roll(edit, ring, rise):
            face.material_index = material
    return shape


def parka(person, body, yoke, trim, lining):
    top = Top(person, body, trim, yoke, lining)
    top.finish_openings(stand_collar(top, 0.062, 2))
    top.line(1, top.hip + LINED)
    chest = person.joint("spine_03").z + 0.07
    yoke_seams.split(top.edit, person, chest, top.yoke)
    hem, throat = top.hip + HEM - 0.03, top.neck.z + 0.015
    top.strip(steps(-0.022, 0.022, 4), steps(throat, hem, 34), 0.007, 1)
    for sign in (1, -1):
        xs = steps(sign * 0.062, sign * 0.150, 5)
        top.strip(xs, steps(top.hip + 0.085, top.hip - 0.035, 5), 0.008, 0, close=(False, False))
        top.strip(steps(sign * 0.058, sign * 0.154, 5), steps(top.hip + 0.108, top.hip + 0.068, 3), 0.014, top.yoke, close=(False, False))
    return top.done()


def cable_sweater(person, wool, rib):
    top = Top(person, wool, rib, ease=0.018, folds=0.009, triangles=4200, hem_grip=0.97)
    def polo(edit, ring):
        rise = [(0.90, UP * 0.012), (0.93, UP * 0.045), (1.08, UP * 0.006), (1.12, UP * -0.030), (1.02, UP * -0.004), (0.92, UP * 0.02)]
        for face in gm.roll(edit, ring, rise):
            face.material_index = 1
    top.finish_openings(polo)
    top.line(1, top.hip + LINED)
    return top.done()


TOPS = {
    "top_parka_linh": lambda p: parka(p, "chr_shell_mustard", "chr_shell_navy", "chr_rib_charcoal", None),
    "top_sweater_marta": lambda p: cable_sweater(p, "chr_cable_plum", "chr_rib_plum"),
}
