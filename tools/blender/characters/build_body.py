"""One character's visible skin (head, neck, hands) on the build's full skeleton.

blender -b -P tools/blender/characters/build_body.py -- <id> <out.fbx>
"""
import os
import sys

import bmesh
import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import character_export as ce  # noqa: E402
import mpfb_api  # noqa: E402
from character_builds import FACES  # noqa: E402

SKIN_BONES = ("head", "neck", "hand", "thumb", "index", "middle", "ring", "pinky")


def visible_skin(person):
    """The basemesh without helpers and without any skin that clothes cover."""
    mesh = person.basemesh
    owners = person.owners(mesh)
    body = mesh.vertex_groups["body"].index
    neck = person.joint("neck_01").z
    keep = set()
    for vertex, owner in zip(mesh.data.vertices, owners):
        if all(g.group != body for g in vertex.groups):
            continue
        shows = owner is None or owner.startswith(SKIN_BONES)
        if shows and not (owner or "").startswith("neck"):
            keep.add(vertex.index)
        elif vertex.co.z > neck - 0.01 and abs(vertex.co.x) < 0.075:
            keep.add(vertex.index)
    for modifier in list(mesh.modifiers):
        if modifier.type != "ARMATURE":
            mesh.modifiers.remove(modifier)
    edit = bmesh.new()
    edit.from_mesh(mesh.data)
    bmesh.ops.delete(edit, geom=[v for v in edit.verts if v.index not in keep], context="VERTS")
    edit.to_mesh(mesh.data)
    edit.free()
    mesh.name = mesh.data.name = "Skin"
    return mesh


def tidy(mesh, bones):
    """Unity needs bone weights only; MPFB's other groups would become dead weights."""
    for group in list(mesh.vertex_groups):
        if group.name not in bones:
            mesh.vertex_groups.remove(group)
    for polygon in mesh.data.polygons:
        polygon.use_smooth = True


if __name__ == "__main__":
    character, out = sys.argv[sys.argv.index("--") + 1:]
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    mpfb_api.enable()
    person = mpfb_api.Person(FACES[character]["build"], character)
    meshes = [visible_skin(person)]
    for kind, extra in person.extras.items():
        extra.name = extra.data.name = kind
        meshes.append(extra)
    for mesh in meshes:
        tidy(mesh, person.bones)
    print("HEIGHT", round(max(v.co.z for v in meshes[0].data.vertices), 3), "TRIS", {m.name: sum(len(p.vertices) - 2 for p in m.data.polygons) for m in meshes})
    ce.keep_only([person.rig, *meshes])
    ce.face_unity(person.rig, meshes)
    ce.export(os.path.abspath(out))
