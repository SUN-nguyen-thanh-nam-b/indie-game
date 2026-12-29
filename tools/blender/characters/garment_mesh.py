"""Mesh steps shared by every garment: cut from the helper mesh, fold, lighten, roll the hems, lay on pieces."""
import bmesh
import bpy
from mathutils import Vector, noise
from mathutils.bvhtree import BVHTree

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


def openings(edit):
    """Every open edge loop, as (centre, edges)."""
    todo = {e for e in edit.edges if e.is_boundary}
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


def surface(edit):
    edit.normal_update()
    edit.verts.ensure_lookup_table()
    edit.faces.ensure_lookup_table()
    return BVHTree.FromBMesh(edit)


def lay_on(edit, tree, rays, height, close=(False, False)):
    """A raised patch: rays is a grid of (origin, direction) hitting the garment; its rim is folded down to the cloth."""
    deform = edit.verts.layers.deform.active
    edit.faces.ensure_lookup_table()
    rows = []
    for i, line in enumerate(rays):
        row = []
        for j, (origin, direction) in enumerate(line):
            spot, normal, face, _ = tree.ray_cast(origin, direction)
            if spot is None:
                raise ValueError(f"patch misses the garment at {tuple(round(c, 3) for c in origin)}")
            rim = (not close[0] and i in (0, len(rays) - 1)) or (not close[1] and j in (0, len(line) - 1))
            lift = -0.004 if rim else height
            vertex = edit.verts.new(spot + normal * lift)
            nearest = min(edit.faces[face].verts, key=lambda v: (v.co - spot).length)
            for bone, weight in nearest[deform].items():
                vertex[deform][bone] = weight
            row.append(vertex)
        rows.append(row)
    faces = []
    for upper, lower in zip(rows, rows[1:]):
        for j in range(len(upper) - 1):
            faces.append(edit.faces.new((upper[j], upper[j + 1], lower[j + 1], lower[j])))
    centre = rays[len(rays) // 2][len(rays[0]) // 2]
    faces[0].normal_update()
    if faces[0].normal.dot(centre[1]) > 0:
        for face in faces:
            face.normal_flip()
    return faces
