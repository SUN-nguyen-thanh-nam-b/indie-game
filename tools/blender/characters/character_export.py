"""FBX export shared by bodies, garments and clips. MPFB people face -Y; Unity wants them facing +Y here (+Z in Unity)."""
import math
import os

import bpy
from mathutils import Matrix

TURN = Matrix.Rotation(math.pi, 4, "Z")
FPS = 30


def face_unity(rig, meshes=()):
    rig.data.transform(TURN)
    for mesh in meshes:
        mesh.data.transform(TURN, shape_keys=True)


def keep_only(objects):
    for obj in list(bpy.data.objects):
        if obj not in objects:
            bpy.data.objects.remove(obj, do_unlink=True)


def export(path, animated=False):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.context.scene.render.fps = FPS
    bpy.ops.export_scene.fbx(
        filepath=path, use_selection=False, object_types={"ARMATURE", "MESH"},
        apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=False,
        add_leaf_bones=False, primary_bone_axis="Y", secondary_bone_axis="X", armature_nodetype="NULL",
        bake_anim=animated, bake_anim_use_all_actions=animated, bake_anim_use_nla_strips=False,
        bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0,
        use_mesh_modifiers=True, mesh_smooth_type="FACE", path_mode="STRIP", embed_textures=False,
    )
    print(f"exported {path}")
