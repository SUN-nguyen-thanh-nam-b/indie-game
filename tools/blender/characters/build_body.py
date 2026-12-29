"""One character's visible skin (head, neck, hands) on the build's full skeleton.

blender -b -P tools/blender/characters/build_body.py -- <id> <out.fbx>
"""
import os
import sys

import bmesh
import bpy
from mathutils import Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import character_export as ce  # noqa: E402
import face_shapes  # noqa: E402
import garment_mesh as gm  # noqa: E402
import mpfb_api  # noqa: E402
from character_builds import FACES  # noqa: E402
from face_textures import MOUTH, move_uv, nearest_uv  # noqa: E402
from outfit_materials import material  # noqa: E402

MOUTH_REACH = 0.045
SKIN_BONES = ("head", "neck", "hand", "thumb", "index", "middle", "ring", "pinky")
NECK_ENDS, SLANT = 0.045, 0.35  # below the neck joint, inside every collar and as slanted
ARM_ENDS = 0.055  # above the wrist, inside every sleeve
HEAD_TRIANGLES, HAND_TRIANGLES, FAR = 4600, 1500, 0.3


def visible_skin(person):
    """(head, hands) as edits: the basemesh without helpers, hidden skin and sockets, on our own skin layout."""
    mesh = person.basemesh
    owners = person.owners(mesh)
    body = mesh.vertex_groups["body"].index
    neck = person.joint("neck_01")
    wrists = {side: (person.joint(f"hand_{side}"), (person.joint(f"lowerarm_{side}") - person.joint(f"hand_{side}")).normalized()) for side in "lr"}
    joint = mesh.vertex_groups["joint-mouth"].index
    around = [v.co for v in mesh.data.vertices if any(g.group == joint for g in v.groups)]
    mouth = sum(around, around[0] * 0) / len(around)
    head, hands = bmesh.new(), bmesh.new()
    for edit in (head, hands):
        edit.from_mesh(mesh.data)
        drop = []
        for vertex, source, owner in zip(edit.verts, mesh.data.vertices, owners):
            skin = any(g.group == body for g in source.groups)
            name = owner or "head"
            if edit is hands:
                wrist, inward = wrists["l" if source.co.x > 0 else "r"]
                shows = name.startswith(SKIN_BONES[2:]) or (name.startswith("lowerarm") and (source.co - wrist).dot(inward) < 2 * ARM_ENDS)
            else:
                shows = name == "head" or (source.co.z > neck.z - 3 * NECK_ENDS and abs(source.co.x) < 0.085)
            if not (skin and shows):
                drop.append(vertex)
        bmesh.ops.delete(edit, geom=drop, context="VERTS")
        if edit is head:
            gm.clip(edit, neck - gm.UP * NECK_ENDS, Vector((0, -SLANT, 1)), clear=True)
        else:
            for sign, (wrist, inward) in zip((1, -1), wrists.values()):
                gm.cut_off(edit, wrist + inward * ARM_ENDS, -inward, [f for f in edit.faces if f.calc_center_median().x * sign > 0])
        repaint(edit, mouth, lambda co: edit is hands or co.z < neck.z + 0.02)
    return face_shapes.back_of_mouth(person, gm.unfold(gm.lighten(head, HEAD_TRIANGLES))), gm.lighten(hands, HAND_TRIANGLES)


def repaint(edit, mouth, is_seam):
    """is_seam(co): skin that goes on inside the clothes; it takes the paint of the nearest skin that has some."""
    layer = edit.loops.layers.uv.active
    drop = []
    for face in edit.faces:
        middle = sum((loop[layer].uv for loop in face.loops), face.loops[0][layer].uv * 0) / len(face.loops)
        if move_uv(*middle) is None:
            if (face.calc_center_median() - mouth).length < MOUTH_REACH:
                for loop in face.loops:
                    loop[layer].uv = MOUTH
            elif is_seam(face.calc_center_median()):
                for loop in face.loops:
                    loop[layer].uv = move_uv(*nearest_uv(*loop[layer].uv))
            else:
                drop.append(face)
            continue
        for loop in face.loops:
            loop[layer].uv = move_uv(*loop[layer].uv) or move_uv(*middle)
    bmesh.ops.delete(edit, geom=drop, context="FACES")


def tidy(mesh, bones):
    """Unity needs bone weights only; MPFB's other groups would become dead weights."""
    for group in list(mesh.vertex_groups):
        if group.name not in bones:
            mesh.vertex_groups.remove(group)
    for polygon in mesh.data.polygons:
        polygon.use_smooth = True


def as_object(person, name, edit, materials, groups=None):
    """A skinned mesh on the person's rig. groups: the vertex groups the edit's weights refer to."""
    mesh = bpy.data.meshes.new(name)
    edit.normal_update()
    edit.to_mesh(mesh)
    edit.free()
    made = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(made)
    for group in groups or person.basemesh.vertex_groups:
        made.vertex_groups.new(name=group.name)
    for entry in materials:
        mesh.materials.append(material(entry))
    if len(materials) == 1:
        for polygon in mesh.polygons:
            polygon.material_index = 0
    tidy(made, person.bones)
    made.parent = person.rig
    made.modifiers.new("Armature", "ARMATURE").object = person.rig
    return made


def dressed_body(person, character):
    """What shows of a dressed character, in near and far versions."""
    face, skin = FACES[character], ["chr_skin_" + character]
    meshes = []
    for name, edit in zip(("Skin", "Hands"), visible_skin(person)):
        triangles = sum(len(f.verts) - 2 for f in edit.faces)
        meshes.append(as_object(person, name + "Far", gm.lighten(edit.copy(), int(triangles * FAR)), skin))
        meshes.append(as_object(person, name, edit, skin))
    looks = {"Eyes": "chr_eye_" + face["eyes"], "Eyebrows": face["brow_material"], "Eyelashes": "chr_lash_black"}
    for kind, extra in person.extras.items():
        edit = bmesh.new()
        edit.from_mesh(extra.data)
        meshes.append(as_object(person, kind, edit, [looks[kind]], extra.vertex_groups))
    face_shapes.add(person, face, meshes)
    return meshes


if __name__ == "__main__":
    character, out = sys.argv[sys.argv.index("--") + 1:]
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    mpfb_api.enable()
    person = mpfb_api.Person(FACES[character]["build"], character)
    meshes = dressed_body(person, character)
    print("BODY", character, {m.name: sum(len(p.vertices) - 2 for p in m.data.polygons) for m in meshes})
    ce.keep_only([person.rig, *meshes])
    ce.face_unity(person.rig, meshes)
    ce.export(os.path.abspath(out))
