"""What shuts a garment from the inside: cloth round the neck, a lining and its upper end."""
import bmesh
from mathutils import Vector

import garment_mesh as gm

UP = Vector((0, 0, 1))


def shut(edit, ring, material, out):
    """Close an opening with a fan of cloth that faces this way; what comes up through it hides the middle."""
    deform = edit.verts.layers.deform.active
    points = list({v for e in ring for v in e.verts})
    middle = edit.verts.new(sum((v.co for v in points), Vector()) / len(points))
    for vertex in points:
        for bone, weight in vertex[deform].items():
            middle[deform][bone] = middle[deform].get(bone, 0) + weight / len(points)
    made = [edit.faces.new((*e.verts, middle)) for e in ring]
    edit.normal_update()
    bmesh.ops.reverse_faces(edit, faces=[f for f in made if f.normal.dot(out) < 0])
    for face in made:
        face.material_index = material


def cover(edit, ring, material, depth):
    """Close an opening a little below its edge, with a dish of cloth of its own."""
    deform = edit.verts.layers.deform.active
    points = list({v for e in ring for v in e.verts})
    centre = sum((v.co for v in points), Vector()) / len(points)
    rows = []
    for down in (0, depth):
        rows.append({})
        for vertex in points:
            copy = rows[-1][vertex] = edit.verts.new(centre + (vertex.co - centre) * 0.97 - UP * down)
            for bone, weight in vertex[deform].items():
                copy[deform][bone] = weight
    rim, floor = rows
    walls = [edit.faces.new((rim[a], rim[b], floor[b], floor[a])) for a, b in (e.verts for e in ring)]
    edit.normal_update()
    bmesh.ops.reverse_faces(edit, faces=[f for f in walls if f.normal.dot(centre - f.calc_center_median()) < 0])
    for face in walls:
        face.material_index = material
    shut(edit, [edit.edges.get((floor[a], floor[b])) for a, b in (e.verts for e in ring)], material, UP)


def cuff(edit, ring, out, material):
    """A ribbed end of a sleeve that folds back inside, shut round the wrist."""
    made = gm.roll(edit, ring, [(0.86, out * 0.004), (0.98, out * 0.022), (0.97, out * 0.022), (0.82, out * 0.002), (0.95, out * -0.03)])
    for face in made:
        face.material_index = material
    shut(edit, [e for f in made for e in f.edges if e.is_boundary], material, out)


def line(edit, faces, material, depth):
    """The inside of the cloth, a little deeper."""
    faces = [g for g in bmesh.ops.duplicate(edit, geom=faces)["geom"] if isinstance(g, bmesh.types.BMFace)]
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
