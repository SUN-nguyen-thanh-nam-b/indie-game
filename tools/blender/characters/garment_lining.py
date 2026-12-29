"""What shuts a garment from the inside: cloth round the neck, a lining and its upper end."""
import bmesh
from mathutils import Vector

import garment_mesh as gm

UP = Vector((0, 0, 1))


def cover(edit, ring, material, depth):
    """Close an opening a little below its edge, with cloth of its own; what comes up through it hides the middle."""
    deform = edit.verts.layers.deform.active
    points = list({v for e in ring for v in e.verts})
    centre = sum((v.co for v in points), Vector()) / len(points)
    copies = {}
    for vertex in points:
        copy = copies[vertex] = edit.verts.new(centre + (vertex.co - centre) * 0.99 - UP * depth)
        for bone, weight in vertex[deform].items():
            copy[deform][bone] = weight
    middle = edit.verts.new(centre - UP * depth)
    for vertex in points:
        for bone, weight in vertex[deform].items():
            middle[deform][bone] = middle[deform].get(bone, 0) + weight / len(points)
    made = [edit.faces.new((copies[e.verts[0]], copies[e.verts[1]], middle)) for e in ring]
    edit.normal_update()
    bmesh.ops.reverse_faces(edit, faces=[f for f in made if f.normal.z < 0])
    for face in made:
        face.material_index = material


def line(edit, faces, material, depth):
    """The inside of the cloth: these faces once more, turned round and a little deeper."""
    made = bmesh.ops.duplicate(edit, geom=faces)["geom"]
    faces = [g for g in made if isinstance(g, bmesh.types.BMFace)]
    bmesh.ops.reverse_faces(edit, faces=faces)
    for face in faces:
        face.material_index = material
    inner = list({v for f in faces for v in f.verts})
    bmesh.ops.smooth_vert(edit, verts=inner, factor=0.5, use_axis_x=True, use_axis_y=True)
    edit.normal_update()
    for vertex in inner:
        vertex.co += vertex.normal * depth
    return faces


def lid(edit, faces, material, holder):
    """Close the upper end of a lining with a fan that looks down. holder: the vertex group its middle hangs on."""
    ends = sorted(gm.openings(edit, faces), key=lambda opening: len(opening[1]))[-2:]
    centre, ring = max(ends, key=lambda opening: opening[0].z)
    middle = edit.verts.new(centre)
    middle[edit.verts.layers.deform.active][holder] = 1.0
    made = [edit.faces.new((*e.verts, middle)) for e in ring]
    edit.normal_update()
    bmesh.ops.reverse_faces(edit, faces=[f for f in made if f.normal.z > 0])
    for face in made:
        face.material_index = material
