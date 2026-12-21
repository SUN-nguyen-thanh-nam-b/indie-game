"""The survivor: a 1.8 m blocky figure, 11 bones, Idle and Walk (1 s loops), one material on a 2x2 atlas.

blender -b --factory-startup -P tools/blender/build_character.py -- Assets/Game/Art/Models/Characters/survivor.fbx

Built facing Blender +Y: the armature export keeps the FBX axes, so Unity maps +Y to +Z. Every part follows one bone rigidly.
The atlas comes from survivor_atlas.py.
"""
import math
import os
import sys

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import blender_shapes as bs  # noqa: E402
from survivor_atlas import TILES, paint_atlas  # noqa: E402

MARGIN = 0.02
BONES = {
    "Hips": ((0, 0, 0.93), (0, 0, 1.05), None),
    "Spine": ((0, 0, 1.05), (0, 0, 1.5), "Hips"),
    "Head": ((0, 0, 1.5), (0, 0, 1.8), "Spine"),
}
for side, x in (("L", 1), ("R", -1)):
    BONES[f"UpperArm.{side}"] = ((0.26 * x, 0, 1.44), (0.265 * x, 0, 1.16), "Spine")
    BONES[f"Forearm.{side}"] = ((0.265 * x, 0, 1.16), (0.27 * x, 0, 0.88), f"UpperArm.{side}")
    BONES[f"UpperLeg.{side}"] = ((0.1 * x, 0, 0.93), (0.1 * x, 0, 0.5), "Hips")
    BONES[f"LowerLeg.{side}"] = ((0.1 * x, 0, 0.5), (0.1 * x, 0, 0.08), f"UpperLeg.{side}")


def part(obj, tile, bone):
    """Bake the part's modifiers, squeeze its UVs into its atlas tile and bind it to one bone."""
    depsgraph = bpy.context.evaluated_depsgraph_get()
    obj.data = bpy.data.meshes.new_from_object(obj.evaluated_get(depsgraph))
    obj.modifiers.clear()
    u0, v0 = TILES[tile]
    uvs = obj.data.uv_layers.active.data
    us_ = [loop.uv[0] for loop in uvs]
    vs_ = [loop.uv[1] for loop in uvs]
    span_u, span_v = max(max(us_) - min(us_), 1e-6), max(max(vs_) - min(vs_), 1e-6)
    for loop in uvs:
        loop.uv = (u0 + MARGIN + (loop.uv[0] - min(us_)) / span_u * (0.5 - 2 * MARGIN),
                   v0 + MARGIN + (loop.uv[1] - min(vs_)) / span_v * (0.5 - 2 * MARGIN))
    obj.data.materials.clear()
    obj.data.materials.append(bc.material(("survivor", (1.0, 1.0, 1.0))))
    group = obj.vertex_groups.new(name=bone)
    group.add(list(range(len(obj.data.vertices))), 1.0, "REPLACE")
    return obj


def body_parts():
    parts = [
        part(bs.sphere("Head", 0.11, (0, 0, 1.675), "fabric", scale=(1.0, 1.05, 1.15)), "skin", "Head"),
        part(bs.sphere("Hair", 0.116, (0, -0.012, 1.705), "fabric", scale=(1.0, 1.05, 0.85)), "leather", "Head"),
        part(bs.cylinder("Neck", 0.05, 0.1, (0, 0, 1.55), "fabric"), "skin", "Spine"),
        part(bc.box("Torso", (0.4, 0.24, 0.5), (0, 0, 1.27), "fabric", bevel=0.03), "jacket", "Spine"),
        part(bc.box("Collar", (0.22, 0.18, 0.05), (0, 0, 1.53), "fabric", bevel=0.01), "jacket", "Spine"),
        part(bc.box("Hem", (0.38, 0.23, 0.13), (0, 0, 0.985), "fabric", bevel=0.02), "jacket", "Hips"),
    ]
    for side, x in (("L", 1), ("R", -1)):
        parts += [
            part(bc.box(f"UpperArm{side}", (0.11, 0.12, 0.3), (0.26 * x, 0, 1.3), "fabric", bevel=0.02), "jacket", f"UpperArm.{side}"),
            part(bc.box(f"Forearm{side}", (0.1, 0.11, 0.27), (0.27 * x, 0, 1.02), "fabric", bevel=0.02), "jacket", f"Forearm.{side}"),
            part(bc.box(f"Hand{side}", (0.08, 0.1, 0.12), (0.27 * x, 0, 0.82), "fabric", bevel=0.02), "skin", f"Forearm.{side}"),
            part(bc.box(f"Thigh{side}", (0.15, 0.17, 0.45), (0.1 * x, 0, 0.705), "fabric", bevel=0.02), "trousers", f"UpperLeg.{side}"),
            part(bc.box(f"Shin{side}", (0.13, 0.15, 0.42), (0.1 * x, 0, 0.29), "fabric", bevel=0.02), "trousers", f"LowerLeg.{side}"),
            part(bc.box(f"Shoe{side}", (0.12, 0.26, 0.08), (0.1 * x, 0.04, 0.04), "fabric", bevel=0.015), "leather", f"LowerLeg.{side}"),
        ]
    return parts


def join(parts):
    """Merge the parts into one mesh; vertex groups merge by name."""
    bpy.ops.object.select_all(action="DESELECT")
    for obj in parts:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    merged = parts[0]
    merged.data.transform(merged.matrix_world)
    merged.matrix_world.identity()
    merged.name = merged.data.name = "Survivor"
    return merged


def armature():
    data = bpy.data.armatures.new("Armature")
    rig = bpy.data.objects.new("Armature", data)
    bpy.context.scene.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="EDIT")
    for name, (head, tail, parent) in BONES.items():
        bone = data.edit_bones.new(name)
        bone.head, bone.tail = head, tail
        if parent:
            bone.parent = data.edit_bones[parent]
            bone.use_connect = False
    bpy.ops.object.mode_set(mode="OBJECT")
    for bone in rig.pose.bones:
        bone.rotation_mode = "XYZ"
    return rig


def forward_sign(rig, name):
    """+1 if a positive local X turn swings the bone's tail towards +Y (the front), else -1."""
    bone = rig.pose.bones[name]
    bone.rotation_euler = (0.3, 0.0, 0.0)
    bpy.context.view_layer.update()
    moved = (rig.matrix_world @ bone.tail).y
    bone.rotation_euler = (0.0, 0.0, 0.0)
    bpy.context.view_layer.update()
    return 1 if moved > 0 else -1


def animate(rig, name, keys):
    """keys: {bone: [(frame, forward_degrees), ...]} plus optional 'Hips.lift' [(frame, metres)]."""
    action = bpy.data.actions.new(name)
    action.use_fake_user = True
    rig.animation_data_create().action = action
    for bone_name, frames in keys.items():
        if bone_name == "Hips.lift":
            bone = rig.pose.bones["Hips"]
            for frame, lift in frames:
                bone.location = (0.0, lift, 0.0)
                bone.keyframe_insert("location", frame=frame)
            continue
        bone = rig.pose.bones[bone_name]
        sign = forward_sign(rig, bone_name)
        for frame, degrees in frames:
            bone.rotation_euler = (sign * math.radians(degrees), 0.0, 0.0)
            bone.keyframe_insert("rotation_euler", frame=frame)
        bone.rotation_euler = (0.0, 0.0, 0.0)
    rig.pose.bones["Hips"].location = (0.0, 0.0, 0.0)
    return action


def cycle(values, offset=0):
    """Five keys over 24 frames (one second at 24 fps), shifted by `offset` frames, first == last."""
    frames = [0, 6, 12, 18, 24]
    shifted = values[offset // 6:] + values[1:offset // 6 + 1] if offset else values
    return list(zip(frames, shifted))


def actions(rig):
    walk = {"Hips.lift": cycle([-0.05, 0.0, -0.05, 0.0, -0.05])}
    for side, offset in (("L", 0), ("R", 12)):
        walk[f"UpperLeg.{side}"] = cycle([25, 0, -25, 0, 25], offset)
        walk[f"LowerLeg.{side}"] = cycle([-5, -5, -10, -40, -5], offset)
        walk[f"UpperArm.{side}"] = cycle([-20, 0, 20, 0, -20], offset)
        walk[f"Forearm.{side}"] = cycle([15, 15, 15, 15, 15])
    idle = {
        "Spine": cycle([0, 1.5, 0, 1.5, 0]),
        "UpperArm.L": cycle([2, 0, -2, 0, 2]), "UpperArm.R": cycle([-2, 0, 2, 0, -2]),
        "Forearm.L": cycle([8, 8, 8, 8, 8]), "Forearm.R": cycle([8, 8, 8, 8, 8]),
    }
    animate(rig, "Idle", idle)
    animate(rig, "Walk", walk)
    rig.animation_data.action = None


def export(path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.context.scene.render.fps = 24
    bpy.context.scene.frame_start, bpy.context.scene.frame_end = 0, 24
    bpy.ops.export_scene.fbx(
        filepath=path, use_selection=False, object_types={"ARMATURE", "MESH"},
        apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False,
        add_leaf_bones=False, primary_bone_axis="Y", secondary_bone_axis="X", armature_nodetype="NULL",
        bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
        bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0,
        mesh_smooth_type="FACE", path_mode="STRIP", embed_textures=False,
    )
    print(f"exported {path}")


if __name__ == "__main__":
    out = bc.output_path()
    bc.reset_scene()
    paint_atlas()
    mesh = join(body_parts())
    rig = armature()
    mesh.parent = rig
    mesh.modifiers.new("Armature", "ARMATURE").object = rig
    actions(rig)
    export(out)
