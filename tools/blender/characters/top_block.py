"""The block every jacket and sweater is cut from: MPFB's tights, padded, hung from the chest and carried on past the hips."""
import math

import bmesh
from mathutils import Vector

import garment_creases
import garment_drape
import garment_lining
import garment_mesh as gm
import garment_patches
import yoke_seams
from limb_frames import ARM, LimbFrames, lay_fabric
from outfit_materials import tile
from top_cut import Cut

UP = Vector((0, 0, 1))
BONES = ("spine", "clavicle", "upperarm", "lowerarm", "pelvis", "thigh", "neck")
ARMPITS = 0.128  # below the shoulder joints; the sides hang from there
NECKLINE = {"f": 0.0, "m": -0.015}  # against the neck joint: men have a shorter neck and a chin closer to the collar
HEM_STEP = 0.045  # between two points round the hem
BELT = 0.12  # above the hip joints
TWIST = 0.24  # above the belt: the cloth takes over the turn of the back little by little, all of it at the armpits
PIT_EASE, PIT_WIDE = 0.026, 0.075  # under the arm even a padded jacket lies close, or its two walls run into each other
UNDER_ARM, PIT_SIZE, PIT_SOFT = 0.08, 0.13, 12  # metres below the shoulder joint, metres round it, how often the hold is shared
FOLDED = 1.7  # radians between two faces under the arm: more looks like a tear
MIDDLE, GENTLE = 0.12, 0.10  # a coat lies in a wide soft fold over a leg, wider than a skirt: bands and pockets stay whole
LINING = 0.011  # behind the cloth; closer and it pokes through when the hem swings
ARMHOLE = 0.20  # below the shoulder joints
LINED = 0.16  # above the hip joints: as far up the cloth has an inside
COVERED = 0.005  # below the neckline: cloth that shuts the collar round the neck
FORK = 0.03  # above the hip joints: the cut stays above the fork of the legs, the skirt of the coat is added on


def bump(value, centre, width):
    return math.exp(-(((value - centre) / width) ** 2))


class Top:
    """body, yoke, trim: material names."""

    def __init__(self, person, cut, body, trim, yoke=None):
        self.person, self.cut = person, cut
        self.materials = [body, trim] + ([yoke] if yoke else [])
        self.yoke = self.materials.index(yoke) if yoke else 0
        self.hip = person.joint("thigh_l").z
        self.hem = self.hip + cut.hem
        self.sleeve_of = None
        self.neck = person.joint("neck_01") + UP * NECKLINE[person.build]
        self.frames = LimbFrames(person, torso_bones=("thigh",))
        self.edit = gm.cut(person, "helper-tights", BONES, self._planes(), self._ease, smooth=6)
        garment_drape.flatten_front(self.edit, person)
        self._hang_from_chest()
        gm.refine(self.edit, 2)
        gm.fold(self.edit, person, self.frames.bind(self.edit), self._folds)
        self.edit = gm.lighten(self.edit, cut.triangles)
        garment_creases.iron(self.edit)
        self._lengthen()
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
        body = self.cut.ease * (1 - 0.55 * near_shoulder) + self.cut.shoulders * near_shoulder
        body += min(0.0, PIT_EASE - body) * bump((co - self._armpit("l" if co.x > 0 else "r")).length, 0, PIT_WIDE)
        return body + (self.cut.hips - body) * low

    def _hang_from_chest(self):
        self.frames.bind(self.edit)
        shoulder = self.person.joint("upperarm_l").z
        chest = shoulder - ARMPITS
        torso = {v for v in self.edit.verts if self.frames.locate(v)[0] == "torso" and v.co.z < shoulder}
        fade = lambda z: max(0.0, min(1.0, (shoulder - z) / (shoulder - chest)))
        sides = chest, self.hip + FORK, self.cut.straight, self._legs()
        garment_drape.drape(self.edit, self.frames.torso.y, torso.__contains__, fade, sides)

    def _legs(self):
        """The thighs the hem goes round, with room to move."""
        legs = gm.cut(self.person, "helper-tights", ("thigh", "pelvis"), [(UP * (self.hip + FORK), -UP), (UP * self.hem, UP)], lambda co: self.cut.hips, smooth=0)
        points = [v.co.copy() for v in legs.verts]
        legs.free()
        return points

    def _lowest(self):
        return min(gm.openings(self.edit), key=lambda opening: opening[0].z)[1]

    def _lengthen(self):
        """Carry the cloth on down past the hips, as one tube round both legs, in even rows so that it bends evenly."""
        fork = self.hip + FORK
        for vertex in {v for e in self._lowest() for v in e.verts}:
            vertex.co.z = fork
        bmesh.ops.remove_doubles(self.edit, verts=[v for v in self.edit.verts if v.co.z < fork + 0.03], dist=0.014)
        pressed_flat = [f for f in self.edit.faces if all(abs(v.co.z - fork) < 1e-5 for v in f.verts)]
        bmesh.ops.delete(self.edit, geom=pressed_flat, context="FACES")
        ring = gm.closer(self.edit, self._lowest(), HEM_STEP)
        gm.even_ring(ring, 6)
        for vertex in {v for e in ring for v in e.verts}:
            vertex.co.z = fork
        drop = (FORK - self.cut.hem) / 4
        gm.roll(self.edit, ring, [(1.004, UP * -drop)] * 4)

    def _still_at_the_hips(self):
        """The cloth under a belt goes with the hips, so what hangs there stays against it when the back bends."""
        deform, groups = self.edit.verts.layers.deform.active, self.person.basemesh.vertex_groups
        hips, arms = groups["pelvis"].index, {group.index for group in groups if group.name.startswith(ARM)}
        for vertex in self.edit.verts:
            weights = vertex[deform]
            body = 1 - gm.ramp(sum(weights[bone] for bone in weights.keys() if bone in arms), 0, 0.5)
            share = body * min(1.0, 1 - (vertex.co.z - self.hip - BELT) / TWIST)
            if share > 0:
                for bone in weights.keys():
                    weights[bone] *= 1 - share
                weights[hips] = weights.get(hips, 0) + share
        garment_drape.join_legs(self.edit, self.person, MIDDLE, GENTLE)
        for side in "lr":
            garment_drape.share_hold(self.edit, self._armpit(side), PIT_SIZE, PIT_SOFT)

    def _folds(self, region, along, co):
        if region == "torso":
            waist = self.person.joint("spine_01").z
            still = gm.ramp(co.z, self.hip + FORK, self.hip + 0.16)
            flat = 1 - bump(co.x, 0, 0.05) if co.y < self.frames.torso.y else 1
            return self.cut.folds * still * flat * (0.25 + 0.6 * bump(co.z, waist, 0.09))
        elbow = (self.person.joint("lowerarm_l") - self.person.joint("upperarm_l")).length
        return self.cut.folds * (0.35 + 0.9 * bump(along, elbow, 0.07) + 0.6 * bump(along, 2 * elbow - 0.06, 0.05))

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
                gm.level(ring, Vector((0, 0, self.hem)), UP)
                trim += gm.roll(self.edit, ring, [(self.cut.grip, UP * -0.004), (1.0, UP * -0.022), (0.995, UP * -0.022), (0.95, UP * 0.002), (1.0, UP * 0.05)])
            else:
                garment_lining.cover(self.edit, ring, 1, COVERED)
                collar(self.edit, ring)
        self._still_at_the_hips()
        for face in trim:
            face.material_index = 1

    def line(self, material, height):
        """The inside of the cloth from the hem up to this height, closed there: or the hem floats when someone looks up at
        it, and whoever looks along the legs of somebody who fell sees the floor through the coat."""
        inside = [f for f in self.edit.faces if f.material_index == 0 and self.hem - 0.01 < f.calc_center_median().z < height
                  and not self.frames.owner(f.verts).startswith(ARM)]
        lining = garment_lining.line(self.edit, inside, material, LINING)
        garment_lining.lid(self.edit, lining, material, self.person.basemesh.vertex_groups["pelvis"].index)

    def refine(self, half, zs):
        """Cut the front finely here, so that a long strip on it bends the way the cloth does."""
        near = lambda: [f for f in self.edit.faces if abs((c := f.calc_center_median()).x) < 2.5 * half and c.y < self.frames.torso.y and zs[-1] - 0.02 < c.z < zs[0] + 0.02]
        for z in zs:
            gm.clip(self.edit, UP * z, UP, faces=near())
        bmesh.ops.remove_doubles(self.edit, verts=list({v for f in near() for v in f.verts}), dist=0.004)

    def strip(self, xs, zs, height, material, front=True, close=(True, False), stiff=False):
        """A patch laid on the front between these x and z lines."""
        y = -1.0 if front else 1.0
        xs, zs = [xs[0], *xs, xs[-1]], zs if close[0] else [zs[0], *zs, zs[-1]]  # twice, for an upright rim
        rays = [[(Vector((x, y, z)), Vector((0, -y, 0))) for x in xs] for z in zs]
        faces = garment_patches.lay_on(self.edit, garment_patches.surface(self.edit), rays, height, close, even=3, stiff=stiff)
        for face in faces:
            face.material_index = material
        return faces

    def set_in_sleeves(self):
        yoke_seams.set_in(self.edit, self.person, ARMHOLE)
        self.sleeve_of = lambda co: yoke_seams.sleeve(self.person, co, co.z < self.hip + LINED)

    def _armpit(self, side):
        out = 1 if side == "l" else -1
        return self.person.joint(f"upperarm_{side}") + Vector((out * yoke_seams.ARMPIT, 0, -UNDER_ARM))

    def done(self):
        pits = [self._armpit(side) for side in "lr"]
        away = lambda co: min((co - pit).length for pit in pits)
        garment_creases.iron(self.edit, FOLDED, 8, {v for v in self.edit.verts if away(v.co) < PIT_SIZE})
        size = lambda index: tile(self.materials[index])
        lay_fabric(self.edit, self.frames, size, self.sleeve_of)
        bmesh.ops.triangulate(self.edit, faces=self.edit.faces[:])  # Unity would fold the uneven faces along a seam its own way
        garment_creases.flatten(self.edit, 1.2 * FOLDED, lambda co: away(co) < 1.6 * PIT_SIZE)
        return self.edit, self.materials
