"""Pieces laid on a garment: pockets, bands, laces."""
from mathutils.bvhtree import BVHTree
from mathutils.interpolate import poly_3d_calc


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


def stiffen(edit, rows):
    """Every column of a patch keeps its length: all of it is held the way it is held on average."""
    deform = edit.verts.layers.deform.active
    for column in zip(*rows):
        held = [dict(vertex[deform].items()) for vertex in column]
        mean = {bone: sum(weights.get(bone, 0) for weights in held) / len(held) for bone in set().union(*held)}
        for vertex in column:
            vertex[deform].clear()
            for bone, weight in mean.items():
                vertex[deform][bone] = weight


def lay_on(edit, tree, rays, height, close=(False, False), even=0, stiff=False):
    """A raised patch: rays is a grid of (origin, direction) hitting the garment; its rim is folded down to the cloth.
    It stands straight off the cloth along its rays, so its edges stay straight over folds. even: how often it is smoothed.
    stiff: it does not crumple where the garment folds."""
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
        stiffen(edit, rows)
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
