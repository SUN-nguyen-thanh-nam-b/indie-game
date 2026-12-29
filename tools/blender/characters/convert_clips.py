"""Quaternius clips on our skeleton, in place, one FBX per build.

blender -b -P tools/blender/characters/convert_clips.py -- <f|m> <ual1.glb> <ual2.glb> <out.fbx>

Both skeletons use the same bone names. Every bone copies the source bone's turn away from its rest pose, after a
correction for limbs that rest in another direction (arms out versus arms down). clip_table.py says what each of our
clips is made of.
"""
import functools
import os
import sys

import bpy
from mathutils import Quaternion

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import character_export as ce  # noqa: E402
import mpfb_api  # noqa: E402
from clip_table import CLIPS, in_hands  # noqa: E402
from motion import Frame, Motion, Skeleton  # noqa: E402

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


def read(source, skeleton, clip, fix):
    """A source clip as turns of our bones."""
    scene = bpy.context.scene
    assign(source, clip)
    start, end = (round(f) for f in clip.frame_range)
    world = source.matrix_world.to_quaternion()
    rest = {b.name: world @ b.matrix_local.to_quaternion() for b in source.data.bones}
    hip = source.matrix_world @ source.data.bones["pelvis"].head_local
    scale = skeleton.head["pelvis"].z / hip.z
    frames = []
    for number in range(start, end + 1):
        scene.frame_set(number)
        turns = {}
        for bone in skeleton.order:
            other = source.pose.bones.get(ALIASES.get(bone, bone))
            if bone == "Root":
                turns[bone] = Quaternion()
            elif other is None:
                turns[bone] = turns[skeleton.parent[bone]].copy()
            else:
                turns[bone] = world @ other.matrix.to_quaternion() @ rest[other.name].inverted() @ fix[bone]
        frames.append(Frame(turns, (source.matrix_world @ source.pose.bones["pelvis"].head - hip) * scale))
    return Motion(skeleton, frames, ce.FPS)


def write(target, skeleton, motion, name):
    action = bpy.data.actions.new(name)
    action.use_fake_user = True
    assign(target, action)
    rest = {b.name: b.matrix_local.to_quaternion() for b in target.data.bones}
    before = {}
    for index, frame in enumerate(motion.frames):
        for bone in skeleton.order:
            parent = skeleton.parent[bone]
            carried = frame.turns[parent] @ rest[bone] if parent else rest[bone]
            local = (carried.inverted() @ frame.turns[bone] @ rest[bone]).normalized()
            if bone in before:
                local.make_compatible(before[bone])
            before[bone] = local
            pose = target.pose.bones[bone]
            pose.rotation_mode = "QUATERNION"
            pose.rotation_quaternion = local
            pose.keyframe_insert("rotation_quaternion", frame=index)
        pelvis = target.pose.bones["pelvis"]
        pelvis.location = rest["pelvis"].inverted() @ frame.hips
        pelvis.keyframe_insert("location", frame=index)
    print("CLIP", name, f"{(len(motion.frames) - 1) / motion.fps:.2f} s")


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
    skeleton = Skeleton(target)
    packs = [load_pack(first), load_pack(second)]
    fixes = [corrections(rig, target) for rig, _ in packs]

    @functools.lru_cache(maxsize=None)
    def pack(clip):
        index = next(i for i, (_, clips) in enumerate(packs) if clip in clips)
        return read(packs[index][0], skeleton, packs[index][1][clip], fixes[index])

    ours = {name: in_hands(name, recipe(pack)) for name, recipe in CLIPS.items()}
    for action in list(bpy.data.actions):
        bpy.data.actions.remove(action)
    for name, motion in ours.items():
        write(target, skeleton, motion, name)
    target.animation_data.action = None
    ce.keep_only([target])
    ce.export(os.path.abspath(out), animated=True)
