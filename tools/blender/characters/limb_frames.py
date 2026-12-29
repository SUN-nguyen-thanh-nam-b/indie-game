"""Where a vertex sits on its limb: along the bone and around it. Folds and fabric direction both follow this."""
import math

from mathutils import Vector

LIMBS = {
    "arm": (("upperarm", "lowerarm"), ("lowerarm", "hand")),
    "leg": (("thigh", "calf"), ("calf", "foot")),
}


ARM = ("upperarm", "lowerarm", "hand")


class LimbFrames:
    """torso_bones: bones whose cloth hangs from the torso instead of wrapping a limb (a jacket over the hips)."""

    def __init__(self, person, torso_bones=()):
        self.names = {g.index: g.name for g in person.basemesh.vertex_groups if g.name in person.bones}
        self.torso_bones = torso_bones
        self.segments = {}
        for limb, pairs in LIMBS.items():
            for side in "lr":
                start = 0
                for bone, following in pairs:
                    a, b = person.joint(f"{bone}_{side}"), person.joint(f"{following}_{side}")
                    self.segments[f"{bone}_{side}"] = (f"{limb}_{side}", a, (b - a).normalized(), start)
                    start += (b - a).length
        for side in "lr":
            self.segments[f"hand_{side}"] = self.segments[f"lowerarm_{side}"]
            self.segments[f"foot_{side}"] = self.segments[f"calf_{side}"]
            self.segments[f"ball_{side}"] = self.segments[f"calf_{side}"]
        self.torso = Vector((0, person.joint("spine_02").y, 0))
        self.deform = None

    def bind(self, edit):
        self.deform = edit.verts.layers.deform.active
        return self

    def order(self, region):
        return ("torso", "arm_l", "arm_r", "leg_l", "leg_r").index(region)

    def owner(self, vertices):
        """The bone with the most weight over these vertices."""
        total = {}
        for vertex in vertices:
            for group, weight in vertex[self.deform].items():
                if group in self.names:
                    total[group] = total.get(group, 0) + weight
        return self.names[max(total, key=total.get)] if total else "spine_02"

    def place(self, bone, co):
        """(region, metres along the limb, unit direction around it, distance from its axis)."""
        if bone in self.segments and not bone.startswith(self.torso_bones or "-"):
            region, origin, axis, start = self.segments[bone]
            offset = co - origin
            along = offset.dot(axis)
            out = offset - axis * along
            front = (Vector((0, -1, 0)) - axis * -axis.y).normalized()
            side = axis.cross(front)
            return region, start + along, Vector((out.dot(side), out.dot(front))).normalized(), out.length
        offset = co - self.torso
        return "torso", -co.z, Vector((offset.x, -offset.y)).normalized(), Vector((offset.x, offset.y)).length

    def locate(self, vertex):
        region, along, around, _ = self.place(self.owner([vertex]), vertex.co)
        return region, along, around


GIRTH = {"torso": 1.0, "arm": 0.42, "leg": 0.50}


def lay_fabric(edit, frames, tile_of, sleeve_of=None):
    """UVs in fabric tiles: the weave runs along each limb and closes round it. tile_of(material index) in metres.
    sleeve_of(co): "l", "r" or None, where a seam and not the body tells what belongs to a sleeve."""
    layer = edit.loops.layers.uv.active or edit.loops.layers.uv.new("UVMap")
    for face in edit.faces:
        tile = tile_of(face.material_index)
        bone = frames.owner(face.verts)
        if sleeve_of:
            side = sleeve_of(face.calc_center_median())
            if bool(side) != bone.startswith(ARM):
                bone = f"upperarm_{side}" if side else "spine_03"
        base = None
        for loop in face.loops:
            region, along, around, _ = frames.place(bone, loop.vert.co)
            angle = math.atan2(around.x, around.y) / (2 * math.pi)
            if base is None:
                base = angle
            angle -= round(angle - base)
            loop[layer].uv = (angle * round(GIRTH[region.split("_")[0]] / tile), -along / tile)


def lay_box(edit, faces, tile_of):
    """UVs in fabric tiles, projected from the side each face looks at. For leather and small pieces."""
    layer = edit.loops.layers.uv.active or edit.loops.layers.uv.new("UVMap")
    for face in faces:
        tile = tile_of(face.material_index)
        face.normal_update()
        axis = max(range(3), key=lambda i: abs(face.normal[i]))
        u, v = ((1, 2), (0, 2), (0, 1))[axis]
        for loop in face.loops:
            loop[layer].uv = (loop.vert.co[u] / tile, loop.vert.co[v] / tile)
