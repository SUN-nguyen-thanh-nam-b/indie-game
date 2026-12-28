"""Quaternius clips on our skeleton, in place, one FBX per build.

blender -b -P tools/blender/characters/convert_clips.py -- <f|m> <ual1.glb> <ual2.glb> <out.fbx>

Both skeletons use the same bone names. Every bone copies the source bone's turn away from its rest pose, after a
correction for limbs that rest in another direction (arms out versus arms down).
"""
import os
import sys

import bpy
from mathutils import Matrix, Quaternion

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import character_export as ce  # noqa: E402
import mpfb_api  # noqa: E402
from clip_table import CLIPS  # noqa: E402

ALIASES = {"head": "Head"}
KEEPS_REST_DIRECTION = ("Root", "pelvis", "spine", "neck", "head", "foot", "ball")


def next_joint(bone):
    """Where a bone points: at its main child joint, which importers and exporters agree on; else its own tail."""
    prefix = {"hand": "middle_01", "upperarm": "lowerarm", "lowerarm": "hand", "thigh": "calf", "calf": "foot", "clavicle": "upperarm"}
    wanted = prefix.get(bone.name.rsplit("_", 1)[0])
    for child in bone.children:
        if (wanted and child.name.startswith(wanted)) or (not wanted and child.name[:5] == bone.name[:5]):
            return child.head_local
    return bone.tail_local


def corrections(source, target):
    result = {}
    for bone in target.data.bones:
        other = source.data.bones.get(ALIASES.get(bone.name, bone.name))
        if other is None or bone.name.startswith(KEEPS_REST_DIRECTION):
            result[bone.name] = Quaternion()
            continue
        turn = source.matrix_world.to_3x3()
        there = (turn @ (next_joint(other) - other.head_local)).normalized()
        here = (next_joint(bone) - bone.head_local).normalized()
        result[bone.name] = here.rotation_difference(there)
    return result


def assign(armature, action):
    data = armature.animation_data or armature.animation_data_create()
    data.action = action
    if action.slots:
        data.action_slot = action.slots[0]


def in_order(bones):
    pending = [b for b in bones if b.parent is None]
    while pending:
        bone = pending.pop(0)
        yield bone
        pending.extend(bone.children)


def convert(source, target, clip, name, fix):
    scene = bpy.context.scene
    assign(source, clip)
    action = bpy.data.actions.new(name)
    action.use_fake_user = True
    start, end = (round(f) for f in clip.frame_range)
    world = source.matrix_world.to_quaternion()
    rest_s = {b.name: world @ b.matrix_local.to_quaternion() for b in source.data.bones}
    rest_t = {b.name: b.matrix_local.to_quaternion() for b in target.data.bones}
    hip_s = (source.matrix_world @ source.data.bones["pelvis"].head_local)
    scale = target.data.bones["pelvis"].head_local.z / hip_s.z
    order = list(in_order(target.data.bones))
    track = {b.name: [] for b in order}
    hips = []
    for frame in range(start, end + 1):
        scene.frame_set(frame)
        posed = {}
        for bone in order:
            other = source.pose.bones.get(ALIASES.get(bone.name, bone.name))
            parent = bone.parent
            carried = posed[parent.name] @ rest_t[parent.name].inverted() @ rest_t[bone.name] if parent else rest_t[bone.name]
            if other is None or bone.name == "Root":
                posed[bone.name] = carried
            else:
                turned = world @ other.matrix.to_quaternion() @ rest_s[other.name].inverted()
                posed[bone.name] = turned @ fix[bone.name] @ rest_t[bone.name]
            local = (carried.inverted() @ posed[bone.name]).normalized()
            if track[bone.name]:
                local.make_compatible(track[bone.name][-1])
            track[bone.name].append(local)
        moved = (source.matrix_world @ source.pose.bones["pelvis"].head - hip_s) * scale
        hips.append(rest_t["pelvis"].inverted() @ moved)
    assign(target, action)
    for bone in target.pose.bones:
        bone.rotation_mode = "QUATERNION"
        for index, local in enumerate(track[bone.name]):
            bone.rotation_quaternion = local
            bone.keyframe_insert("rotation_quaternion", frame=index)
    pelvis = target.pose.bones["pelvis"]
    for index, offset in enumerate(hips):
        pelvis.location = offset
        pelvis.keyframe_insert("location", frame=index)
    print("CLIP", name, end - start + 1, "frames")


def load_pack(path):
    before = set(bpy.data.objects), set(bpy.data.actions)
    bpy.ops.import_scene.gltf(filepath=path)
    rig = next(o for o in bpy.data.objects if o not in before[0] and o.type == "ARMATURE")
    clips = {a.name.split(".")[0]: a for a in bpy.data.actions if a not in before[1]}
    rig.matrix_world = ce.TURN @ rig.matrix_world
    bpy.context.view_layer.update()
    return rig, clips


if __name__ == "__main__":
    build, first, second, out = sys.argv[sys.argv.index("--") + 1:]
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    mpfb_api.enable()
    bpy.context.scene.render.fps = ce.FPS
    target = mpfb_api.Person(build).rig
    ce.face_unity(target)
    packs = {"ual1": load_pack(first), "ual2": load_pack(second)}
    fixes = {key: corrections(rig, target) for key, (rig, _) in packs.items()}
    for name, (pack, clip, _) in CLIPS.items():
        rig, clips = packs[pack]
        convert(rig, target, clips[clip], name, fixes[pack])
    for action in list(bpy.data.actions):
        if action.name not in CLIPS:
            bpy.data.actions.remove(action)
    target.animation_data.action = None
    ce.keep_only([target])
    ce.export(os.path.abspath(out), animated=True)
