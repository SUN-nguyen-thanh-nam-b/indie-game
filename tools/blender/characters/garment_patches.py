"""Pieces laid on a garment: pockets, bands, laces; and pieces cut out of its own cloth."""
import math

import bmesh
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.interpolate import poly_3d_calc

import garment_mesh as gm

SEAM = 0.5  # where across its tile a woven fabric has a stitched seam; see outfit_textures.py
RIM, SLIVER = 0.004, 0.0025  # how wide the edge of a sewn-on piece slopes; points closer than this on its outline become one


def surface(edit):
    edit.normal_update()
    edit.verts.ensure_lookup_table()
    edit.faces.ensure_lookup_table()
    return BVHTree.FromBMesh(edit)


def evened(grid, times):
    """A grid of numbers, each averaged with its neighbours along both ways."""
    def blurred(lines):
        near = [[line[max(0, i - 1):i + 2] for i in range(len(line))] for line in lines]
        return [[sum(part) / len(part) for part in parts] for parts in near]
    for _ in range(times):
        grid = list(zip(*blurred(list(zip(*blurred(grid))))))
    return grid


def stiffen(edit, rows, share):
    """Every column of a patch keeps its length: all of it is held the way its lower part, this share of it, is held on average."""
    deform = edit.verts.layers.deform.active
    for column in zip(*rows):
        held = [dict(vertex[deform].items()) for vertex in column]
        lower = held[-math.ceil(len(held) * share):]
        mean = {bone: sum(weights.get(bone, 0) for weights in lower) / len(lower) for bone in set().union(*held)}
        for vertex in column:
            vertex[deform].clear()
            for bone, weight in mean.items():
                vertex[deform][bone] = weight


def sew_on(edit, spots, way, height, near):
    """A piece that is the cloth itself inside this outline, raised a little: it bends with the garment and has no open edge.
    spots: the corners of a convex outline; way: from outside towards the cloth; near(face): the cloth it may be cut from."""
    middle = sum(spots, spots[0] * 0) / len(spots)
    sides = []
    for spot, following in zip(spots, spots[1:] + spots[:1]):
        inwards = (following - spot).cross(way).normalized()
        sides.append((spot, following, inwards if inwards.dot(middle - spot) > 0 else -inwards))
    edit.normal_update()
    facing = lambda: [f for f in edit.faces if near(f) and f.normal.dot(way) < -0.1]
    for spot, following, inwards in sides:
        along = (following - spot).normalized()
        def crossed(face):
            runs, deep = zip(*(((v.co - spot).dot(along), (v.co - spot).dot(inwards)) for v in face.verts))
            return min(deep) < 0 < max(deep) and max(runs) > 0 and min(runs) < (following - spot).length
        gm.clip(edit, spot, inwards, faces=[f for f in facing() if crossed(f)])
    depth = lambda co: min((co - spot).dot(inwards) for spot, _, inwards in sides)
    rim = {v for f in facing() for v in f.verts if abs(depth(v.co)) < SLIVER}
    bmesh.ops.remove_doubles(edit, verts=list(rim), dist=SLIVER)
    piece = [f for f in facing() if depth(f.calc_center_median()) > 0]
    return piece + bmesh.ops.inset_region(edit, faces=piece, thickness=RIM, depth=height, use_even_offset=True)["faces"]


def lay_beside_the_seam(edit, faces, axis_y, tile_of):
    """UVs for flaps and belts: seen from outside, with the seam of the fabric at the farthest from their middle."""
    if not faces:
        return
    layer = edit.loops.layers.uv.active
    for piece in _pieces(faces):
        spots = [v.co for f in piece for v in f.verts]
        middle = sum(spots, spots[0] * 0) / len(spots)
        out = Vector((middle.x, middle.y - axis_y, 0)).normalized()
        aside = Vector((-out.y, out.x, 0))
        farthest = max(spot.dot(out) for spot in spots)
        for face in piece:
            size = tile_of(face.material_index)
            for loop in face.loops:
                across = (loop.vert.co - middle).dot(aside)
                back = (farthest - loop.vert.co.dot(out)) / 2  # over the edge the fabric goes on down to the garment
                loop[layer].uv = (SEAM + 0.5 + (across + math.copysign(back, across)) / size, loop.vert.co.z / size)


def _pieces(faces):
    """Faces that hang together, as lists."""
    todo = set(faces)
    while todo:
        stack, piece = [todo.pop()], []
        while stack:
            piece.append(face := stack.pop())
            beside = {o for e in face.edges for o in e.link_faces} & todo
            todo -= beside
            stack += beside
        yield piece


def lay_on(edit, tree, rays, height, close=(False, False), even=0, stiff=0.0):
    """A raised patch: rays is a grid of (origin, direction) hitting the garment; its rim is folded down to the cloth.
    It stands straight off the cloth along its rays, so its edges stay straight over folds. even: how often it is smoothed.
    stiff: it does not crumple where the garment folds, but goes with what lies under this share of it, from below."""
    deform = edit.verts.layers.deform.active
    edit.faces.ensure_lookup_table()
    hits = [[tree.ray_cast(origin, direction) for origin, direction in line] for line in rays]
    for line, found in zip(rays, hits):
        for (origin, _), hit in zip(line, found):
            if hit[0] is None:
                raise ValueError(f"patch misses the garment at {tuple(round(c, 3) for c in origin)}")
    depths = [[hit[3] for hit in found] for found in hits]
    smooth = evened(depths, even)
    rows = []
    for i, line in enumerate(rays):
        row = []
        for j, (origin, direction) in enumerate(line):
            spot, _, face, _ = hits[i][j]
            rim = (not close[0] and i in (0, len(rays) - 1)) or (not close[1] and j in (0, len(line) - 1))
            depth = depths[i][j] + 0.004 if rim else min(smooth[i][j], depths[i][j] + height / 2) - height
            vertex = edit.verts.new(origin + direction * depth)
            corners = edit.faces[face].verts
            for share, corner in zip(poly_3d_calc([v.co for v in corners], spot), corners):
                for bone, weight in corner[deform].items():
                    vertex[deform][bone] = vertex[deform].get(bone, 0) + weight * share
            row.append(vertex)
        rows.append(row)
    if stiff:
        stiffen(edit, rows, stiff)
    faces = []
    for upper, lower in zip(rows, rows[1:]):
        for j in range(len(upper) - 1):
            faces.append(edit.faces.new((upper[j], upper[j + 1], lower[j + 1], lower[j])))
    centre = rays[len(rays) // 2][len(rays[0]) // 2]
    across = len(rays[0]) - 1
    middle = faces[(len(rays) - 1) // 2 * across + across // 2]  # not one of the upright rim
    middle.normal_update()
    if middle.normal.dot(centre[1]) > 0:
        for face in faces:
            face.normal_flip()
    return faces
