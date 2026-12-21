"""Round shapes for small props: closed cylinders/frustums, spheres and tori with smooth shading.

`spec` is what blender_common.material accepts: an art role or (name, (r, g, b)).
"""
import bmesh
import bpy

import blender_common as bc


def _finish(name, bm, center, spec, rotation, smooth, tile):
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    bc.metric_uv(mesh, tile=tile)
    mesh.materials.append(bc.material(spec))
    for poly in mesh.polygons:
        poly.use_smooth = smooth
    obj = bpy.data.objects.new(name, mesh)
    obj.location = center
    obj.rotation_euler = rotation
    bpy.context.scene.collection.objects.link(obj)
    return obj


def frustum(name, radius_bottom, radius_top, depth, center, spec, rotation=(0.0, 0.0, 0.0), segments=20, tile=0.25):
    """Closed frustum along local Z, centred on `center`; equal radii give a cylinder."""
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segments,
                          radius1=radius_bottom, radius2=radius_top, depth=depth)
    return _finish(name, bm, center, spec, rotation, True, tile)


def cylinder(name, radius, depth, center, spec, rotation=(0.0, 0.0, 0.0), segments=20):
    return frustum(name, radius, radius, depth, center, spec, rotation, segments)


def sphere(name, radius, center, spec, scale=(1.0, 1.0, 1.0), segments=(20, 12)):
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=segments[0], v_segments=segments[1], radius=radius)
    for vert in bm.verts:
        vert.co.x *= scale[0]
        vert.co.y *= scale[1]
        vert.co.z *= scale[2]
    return _finish(name, bm, center, spec, (0.0, 0.0, 0.0), True, 0.25)


def torus(name, major, minor, center, spec, rotation=(0.0, 0.0, 0.0), segments=(24, 8)):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=segments[0], minor_segments=segments[1],
                                     location=center, rotation=rotation)
    obj = bpy.context.active_object
    obj.name = name
    bc.metric_uv(obj.data, tile=0.25)
    obj.data.materials.append(bc.material(spec))
    for poly in obj.data.polygons:
        poly.use_smooth = True
    return obj
