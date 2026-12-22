"""Build shapes in Unity's coordinates (Y up, +Z = front of the model) and let the FBX export land them there.

Unity (x, y, z) is Blender (-x, -z, y) under the export settings in blender_common.export_fbx.
A model's origin is its pivot in Unity: the floor centre for furniture, the hinge for a lid.
"""
import math

import bmesh
import bpy

import blender_common as bc
import blender_shapes as bs

HALF_PI = math.pi / 2
AXIS_ROTATION = {"x": (0.0, HALF_PI, 0.0), "y": (0.0, 0.0, 0.0), "z": (HALF_PI, 0.0, 0.0)}


def point(x, y, z):
    return (-x, -z, y)


def box(name, size, center, spec, bevel=0.005):
    """Axis-aligned box: `size` and `center` in Unity metres."""
    sx, sy, sz = size
    return bc.box(name, (sx, sz, sy), point(*center), spec, bevel=bevel)


def tilted_box(name, size, center, spec, pitch=0.0, bevel=0.005):
    """Box turned by `pitch` radians around Unity X: positive lifts its -Z end and leans its top towards +Z."""
    sx, sy, sz = size
    return bc.box(name, (sx, sz, sy), point(*center), spec, bevel=bevel, rotation=(pitch, 0.0, 0.0))


def rolled_box(name, size, center, spec, roll=0.0, yaw=0.0, bevel=0.005):
    """Box turned by `roll` radians around Unity Z (a spoke, a roof slope), then by `yaw` around Unity Y."""
    sx, sy, sz = size
    return bc.box(name, (sx, sz, sy), point(*center), spec, bevel=bevel, rotation=(0.0, roll, yaw))


def turned_box(name, size, center, spec, pitch=0.0, yaw=0.0, bevel=0.005):
    """Box pitched like `tilted_box`, then turned by `yaw` around Unity Y: a frond, a leaning plank, a splayed leg."""
    sx, sy, sz = size
    return bc.box(name, (sx, sz, sy), point(*center), spec, bevel=bevel, rotation=(pitch, 0.0, yaw))


def rod(name, radius, length, center, spec, axis="y", segments=12):
    """Closed cylinder along a Unity axis."""
    return bs.cylinder(name, radius, length, point(*center), spec, rotation=AXIS_ROTATION[axis], segments=segments)


def cone(name, radius_bottom, radius_top, height, center, spec, segments=20):
    """Closed frustum standing on Unity Y."""
    return bs.frustum(name, radius_bottom, radius_top, height, point(*center), spec, segments=segments)


def ball(name, radius, center, spec, scale=(1.0, 1.0, 1.0), segments=(20, 12)):
    sx, sy, sz = scale
    return bs.sphere(name, radius, point(*center), spec, scale=(sx, sz, sy), segments=segments)


def ring(name, major, minor, center, spec, axis="y", segments=(24, 8)):
    """Torus around a Unity axis: a hoop, a wheel rim, a handle."""
    return bs.torus(name, major, minor, point(*center), spec, rotation=AXIS_ROTATION[axis], segments=segments)


def arch(name, length, radius, rise, center, spec, segments=12):
    """Half cylinder lying along Unity X: flat side down at `center`, `radius` front to back, `rise` high."""
    bm = bmesh.new()
    rings = []
    for x in (-length / 2, length / 2):
        ring = []
        for i in range(segments + 1):
            angle = math.pi * i / segments
            ring.append(bm.verts.new(point(x, rise * math.sin(angle), radius * math.cos(angle))))
        rings.append(ring)
    for i in range(segments):
        bm.faces.new((rings[0][i], rings[0][i + 1], rings[1][i + 1], rings[1][i]))
    bm.faces.new(rings[0])
    bm.faces.new(list(reversed(rings[1])))
    bm.faces.new((rings[0][segments], rings[0][0], rings[1][0], rings[1][segments]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    bc.metric_uv(mesh)
    mesh.materials.append(bc.material(spec))
    obj = bpy.data.objects.new(name, mesh)
    obj.location = point(*center)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def shift(parts, offset):
    """Move parts by a Unity offset, e.g. to put a lid's hinge on the origin."""
    dx, dy, dz = point(*offset)
    for part in parts:
        part.location = (part.location[0] + dx, part.location[1] + dy, part.location[2] + dz)
    return parts


def settle(parts):
    """Move parts so their joint bounds rest on Unity y = 0, centred on x and z."""
    bpy.context.view_layer.update()
    corners = [part.matrix_world @ v.co for part in parts for v in part.data.vertices]
    low = [min(c[i] for c in corners) for i in range(3)]
    high = [max(c[i] for c in corners) for i in range(3)]
    offset = (-(low[0] + high[0]) / 2, -(low[1] + high[1]) / 2, -low[2])
    for part in parts:
        part.location = tuple(part.location[i] + offset[i] for i in range(3))
    return parts
