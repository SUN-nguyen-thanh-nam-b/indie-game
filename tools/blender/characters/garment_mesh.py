"""Mesh steps shared by every garment: cut from the helper mesh, fold, lighten, roll the hems."""
import bmesh
import bpy
from mathutils import Vector, noise

UP = Vector((0, 0, 1))


def ramp(value, start, end):
    t = max(0.0, min(1.0, (value - start) / (end - start)))
    return t * t * (3 - 2 * t)


def cut(person, helper, bones, planes, offset, smooth=3):
    """Faces of `helper` ruled by `bones`, clipped by planes (point, normal towards the kept side), pushed out by offset(co)."""
    source = person.basemesh
    owners = person.owners(source)
    group = source.vertex_groups[helper].index
    edit = bmesh.new()
    edit.from_mesh(source.data)
    edit.verts.ensure_lookup_table()
    deform = edit.verts.layers.deform.active
    drop = [v for v in edit.verts if group not in v[deform] or (bones and not (owners[v.index] or "").startswith(bones))]
    bmesh.ops.delete(edit, geom=drop, context="VERTS")
    for point, normal in planes:
        clip(edit, point, normal, clear=True)
    for _ in range(smooth):
        bmesh.ops.smooth_vert(edit, verts=edit.verts[:], factor=0.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    push(edit, lambda vertex: offset(vertex.co))
    return edit


def clip(edit, point, normal, clear=False, faces=None):
    """Slice along a plane, all of it or only these faces; with clear, drop the side the normal points away from."""
    parts = edit.verts[:] + edit.edges[:] + edit.faces[:]
    if faces is not None:
        parts = list({v for f in faces for v in f.verts}) + list({e for f in faces for e in f.edges}) + faces
    bmesh.ops.bisect_plane(edit, geom=parts, plane_co=point, plane_no=normal, clear_inner=clear)
    if clear:
        bmesh.ops.delete(edit, geom=[v for v in edit.verts if not v.link_faces], context="VERTS")


def push(edit, distance):
    """Move every vertex along its normal by distance(vertex)."""
    edit.normal_update()
    for vertex, normal, amount in [(v, v.normal.copy(), distance(v)) for v in edit.verts]:
        vertex.co += normal * amount


def refine(edit, cuts):
    bmesh.ops.subdivide_edges(edit, edges=edit.edges[:], cuts=cuts, use_grid_fill=True, smooth=0.6)


def crease(point, sharpness=2.5):
    """0..1 with narrow ridges, like cloth that buckles instead of rolling."""
    return (1 - abs(noise.noise(point))) ** sharpness


def fold(edit, person, frames, amount, spread=0.055, wide=0.55):
    """Folds that run round each limb. amount(region, along, co) in metres; frames from limb_frames."""
    def height(vertex):
        region, along, around = frames.locate(vertex)
        size = amount(region, along, vertex.co)
        if size == 0:
            return 0
        seed = Vector((0, 0, 7.3 * frames.order(region)))
        ring = Vector((around.x * wide, around.y * wide, along / spread + around.x * 0.8)) + seed
        return size * (crease(ring) + 0.45 * crease(ring * 2.1 + seed) - 0.75)
    push(edit, height)


def lighten(edit, triangles):
    """Collapse down to about this many triangles, keeping weights and open edges."""
    now = sum(len(f.verts) - 2 for f in edit.faces)
    if now <= triangles:
        return edit
    mesh = bpy.data.meshes.new("lighten")
    edit.to_mesh(mesh)
    edit.free()
    holder = bpy.data.objects.new("lighten", mesh)
    bpy.context.collection.objects.link(holder)
    modifier = holder.modifiers.new("Decimate", "DECIMATE")
    modifier.ratio = triangles / now
    graph = bpy.context.evaluated_depsgraph_get()
    graph.update()
    lighter = bpy.data.meshes.new_from_object(holder.evaluated_get(graph))
    edit = bmesh.new()
    edit.from_mesh(lighter)
    bpy.data.objects.remove(holder, do_unlink=True)
    return edit


def unfold(edit):
    """Collapsing can flip a small face over, which shows as a dark speck; close each of those up."""
    for _ in range(4):
        edit.normal_update()
        flipped = [f for f in edit.faces if (around := [o for e in f.edges for o in e.link_faces if o is not f])
                   and all(f.normal.dot(o.normal) < 0 for o in around)]
        if not flipped:
            break
        edges = {min(f.edges, key=lambda e: e.calc_length()) for f in flipped}
        bmesh.ops.collapse(edit, edges=list(edges), uvs=False)
    return edit


def iron(edit, sharpest=1.2, times=12):
    """Creases sharper than this (radians), as in an armpit where the padding runs into itself, are pulled flatter."""
    for _ in range(times):
        edit.normal_update()
        sharp = {v for e in edit.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > sharpest for v in e.verts}
        if not sharp:
            break
        around = sharp | {e.other_vert(v) for v in sharp for e in v.link_edges}
        bmesh.ops.smooth_vert(edit, verts=[v for v in around if not v.is_boundary], factor=0.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)


def openings(edit, faces=None):
    """Every open edge loop, or those of these faces, as (centre, edges)."""
    todo = {e for e in (edit.edges if faces is None else {e for f in faces for e in f.edges}) if e.is_boundary}
    found = []
    while todo:
        stack = [todo.pop()]
        ring = set(stack)
        while stack:
            for vertex in stack.pop().verts:
                for edge in vertex.link_edges:
                    if edge in todo:
                        todo.discard(edge)
                        ring.add(edge)
                        stack.append(edge)
        points = {v for e in ring for v in e.verts}
        found.append((sum((v.co for v in points), Vector()) / len(points), list(ring)))
    return found


def level(ring, point, normal):
    """Flatten an opening onto a plane so its hem is straight."""
    normal = normal.normalized()
    for vertex in {v for e in ring for v in e.verts}:
        vertex.co -= normal * (vertex.co - point).dot(normal)


def closer(edit, ring, step):
    """Halve the edges of an opening until none is longer than step."""
    while long := [e for e in ring if e.calc_length() > step]:
        bmesh.ops.subdivide_edges(edit, edges=long, cuts=1)
        ring = min(openings(edit), key=lambda opening: abs(opening[0].z - long[0].verts[0].co.z))[1]
    return ring


def even_ring(ring, times):
    """Take the ripples out of an opening, along its plane."""
    beside = {}
    for a, b in (e.verts for e in ring):
        beside.setdefault(a, []).append(b)
        beside.setdefault(b, []).append(a)
    for _ in range(times):
        for vertex, spot in [(v, sum((n.co for n in near), v.co * 2) / (2 + len(near))) for v, near in beside.items()]:
            vertex.co = spot


def roll(edit, ring, steps):
    """Extrude an opening step by step; each step is (scale about its centre, offset). Returns the new faces."""
    faces = []
    for scale, offset in steps:
        made = bmesh.ops.extrude_edge_only(edit, edges=ring)["geom"]
        points = [g for g in made if isinstance(g, bmesh.types.BMVert)]
        centre = sum((v.co for v in points), Vector()) / len(points)
        for vertex in points:
            vertex.co = centre + (vertex.co - centre) * scale + offset
        faces += [g for g in made if isinstance(g, bmesh.types.BMFace)]
        ring = [g for g in made if isinstance(g, bmesh.types.BMEdge) and g.is_boundary]
    return faces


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
    ends = sorted(openings(edit, faces), key=lambda opening: len(opening[1]))[-2:]
    centre, ring = max(ends, key=lambda opening: opening[0].z)
    middle = edit.verts.new(centre)
    middle[edit.verts.layers.deform.active][holder] = 1.0
    made = [edit.faces.new((*e.verts, middle)) for e in ring]
    edit.normal_update()
    bmesh.ops.reverse_faces(edit, faces=[f for f in made if f.normal.z > 0])
    for face in made:
        face.material_index = material
