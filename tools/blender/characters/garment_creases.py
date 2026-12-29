"""Takes creases out of cloth that no cloth would have."""
import bmesh


def iron(edit, sharpest=1.2, times=12, cloth=None):
    """Creases sharper than this (radians), as in an armpit where the padding runs into itself, are pulled flatter; cloth: only these points."""
    for _ in range(times):
        edit.normal_update()
        sharp = {v for e in edit.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > sharpest for v in e.verts if cloth is None or v in cloth}
        if not sharp:
            break
        around = sharp | {e.other_vert(v) for v in sharp for e in v.link_edges}
        bmesh.ops.smooth_vert(edit, verts=[v for v in around if not v.is_boundary and (cloth is None or v in cloth)], factor=0.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)


def flatten(edit, sharpest, near):
    """Two small faces folded against each other: close them up until no edge bends more than this (radians). near(co): where."""
    for _ in range(12):
        edit.normal_update()
        folds = [e for e in edit.edges if len(e.link_faces) == 2 and near(e.verts[0].co) and e.calc_face_angle(0) > sharpest]
        if not folds:
            break
        bmesh.ops.collapse(edit, edges=list({min((s for f in e.link_faces for s in f.edges), key=lambda s: s.calc_length()) for e in folds}), uvs=True)
