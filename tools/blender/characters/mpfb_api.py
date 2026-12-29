"""Dressed-only people from MPFB: one skeleton per build, one face per character.

Needs BLENDER_USER_RESOURCES from mpfb_setup.sh.
"""
import importlib
import os
import sys

import addon_utils
import bpy
from mathutils import Vector

from character_builds import BUILDS, FACES, NEUTRAL_RACE

RIG = "game_engine"
HEAD_SIZE = 1.07
HEM_BONES = ("hem_front_l", "hem_front_r", "hem_back_l", "hem_back_r")


def enable():
    if addon_utils.enable("bl_ext.user_default.mpfb", default_set=True) is None:
        raise SystemExit("MPFB is missing: run mpfb_setup.sh and set BLENDER_USER_RESOURCES")


def service(module, name):
    for key in list(sys.modules):
        if key.endswith("mpfb.services." + module):
            return getattr(importlib.import_module(key), name)
    raise SystemExit(f"MPFB service {module} is not loaded")


def asset(*parts):
    path = service("locationservice", "LocationService").get_user_data(os.path.join(*parts))
    if not os.path.exists(path):
        raise SystemExit(f"missing MPFB asset {path}")
    return path


def _mesh(build, race, age, targets):
    """A basemesh with its shape baked in: no shape keys left."""
    human, target = service("humanservice", "HumanService"), service("targetservice", "TargetService")
    macro = target.get_default_macro_info_dict()
    macro.update(BUILDS[build], age=age, race=dict(race))
    mesh = human.create_human(macro_detail_dict=macro)
    root = service("locationservice", "LocationService").get_mpfb_data("targets")
    for name, weight in targets:
        for side in ("l-", "r-") if "*" in name else ("",):
            target.load_target(mesh, os.path.join(root, name.replace("*", side) + ".target.gz"), weight=weight)
    target.bake_targets(mesh)
    _enlarge_head(mesh)
    return mesh


def _enlarge_head(mesh):
    """Padded winter clothes make a true-to-life head look small."""
    group = mesh.vertex_groups["joint-neck"].index
    joint = [v.co for v in mesh.data.vertices if any(g.group == group for g in v.groups)]
    neck = sum(joint, joint[0] * 0) / len(joint)
    top = mesh.vertex_groups["joint-head"].index
    joint = [v.co for v in mesh.data.vertices if any(g.group == top for g in v.groups)]
    skull = sum(joint, joint[0] * 0) / len(joint)
    for vertex in mesh.data.vertices:
        if vertex.co.z > neck.z and abs(vertex.co.x) < 0.2:
            t = min(1.0, (vertex.co.z - neck.z) / (skull.z - neck.z))
            vertex.co = skull + (vertex.co - skull) * (1 + (HEAD_SIZE - 1) * t)


class Person:
    """`basemesh` keeps MPFB's helper geometry (garments are cut from it); `extras` are eyes, brows and lashes."""

    def __init__(self, build, face_id=None):
        self.build = build
        self.basemesh = _mesh(build, NEUTRAL_RACE, BUILDS[build]["age"], [])
        human = service("humanservice", "HumanService")
        self.rig = human.add_builtin_rig(self.basemesh, RIG)
        self.rig.name = self.rig.data.name = "Armature"
        self._add_hem_bones()
        self.extras = {}
        if face_id:
            self._wear_face(FACES[face_id])

    def joint(self, bone):
        return self.rig.data.bones[bone].head_local.copy()

    def _add_hem_bones(self):
        """Cloth round both legs hangs on these: the front goes along with a leg that swings ahead, the back with one that
        trails. The game turns them (HangingHem.cs)."""
        self.add_hip_bones({name: self.joint(f"thigh_{name[-1]}") for name in HEM_BONES})

    def add_hip_bones(self, spots):
        """Bones that hang from the hips at these spots, and the index of the vertex group of each."""
        bpy.context.view_layer.objects.active = self.rig
        bpy.ops.object.mode_set(mode="EDIT")
        bones = self.rig.data.edit_bones
        for name, spot in spots.items():
            bone = bones.new(name)
            bone.head = spot
            bone.tail = bone.head - Vector((0, 0, 0.1))
            bone.parent = bones["pelvis"]
        bpy.ops.object.mode_set(mode="OBJECT")
        self.bones = {bone.name for bone in self.rig.data.bones}
        return {name: self.basemesh.vertex_groups.new(name=name).index for name in spots}

    def _wear_face(self, face):
        """Blend the face in from the middle of the neck up; below it stays the build's own shape."""
        other = _mesh(self.build, face["race"], face["age"], face["targets"])
        low, high = self.joint("neck_01").z + 0.02, self.joint("head").z + 0.02
        ring = [v.index for v in self.basemesh.data.vertices if abs(v.co.z - high) < 0.015 and abs(v.co.x) < 0.09]
        mine, theirs = self.basemesh.data.vertices, other.data.vertices
        shift = sum(((mine[i].co - theirs[i].co) for i in ring), mine[0].co * 0) / len(ring)
        for vertex in mine:
            if vertex.co.z <= low or abs(vertex.co.x) > 0.2:
                continue
            t = min(1.0, (vertex.co.z - low) / (high - low))
            t = t * t * (3 - 2 * t)
            vertex.co = vertex.co.lerp(theirs[vertex.index].co + shift, t)
        bpy.data.objects.remove(other, do_unlink=True)
        human = service("humanservice", "HumanService")
        human.set_character_skin(asset("skins", face["skin"], face["skin"] + ".mhmat"), self.basemesh, skin_type="GAMEENGINE")
        for kind, folder, name in (("Eyes", "eyes", "low-poly"), ("Eyebrows", "eyebrows", face["brows"]), ("Eyelashes", "eyelashes", "eyelashes01")):
            self.extras[kind] = human.add_mhclo_asset(asset(folder, name, name + ".mhclo"), self.basemesh, asset_type=kind, subdiv_levels=0, material_type="GAMEENGINE")

    def owners(self, mesh_object):
        """Per vertex: the bone with the most weight, or None."""
        names = {g.index: g.name for g in mesh_object.vertex_groups}
        result = []
        for vertex in mesh_object.data.vertices:
            weights = [(g.weight, names[g.group]) for g in vertex.groups if names[g.group] in self.bones]
            result.append(max(weights)[1] if weights else None)
        return result
