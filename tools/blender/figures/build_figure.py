"""One haunt figure as an FBX on the men's skeleton, with a lighter mesh for a distance. Unity gives it its height.

BLENDER_USER_RESOURCES=.cache/characters/mpfb blender -b --python-exit-code 1 -P tools/blender/figures/build_figure.py -- <id> <out.fbx>
"""
import os
import sys

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [HERE, os.path.join(HERE, "../characters")]

import character_export as ce  # noqa: E402
import greybox  # noqa: E402
import mpfb_api  # noqa: E402
from build_body import as_object  # noqa: E402

BUILD = "m"
FIGURES = {"portrait": greybox.portrait}


def meshes_of(person, shape):
    greybox.material()
    made = [as_object(person, name, shape(person, far=name == "far"), [greybox.GREY]) for name in ("near", "far")]
    for mesh in made:
        mesh.data.shade_flat()
    return made


def main():
    figure, out = sys.argv[sys.argv.index("--") + 1:]
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    mpfb_api.enable()
    person = mpfb_api.Person(BUILD)
    meshes = meshes_of(person, FIGURES[figure])
    print("FIGURE", figure, {m.name: sum(len(p.vertices) - 2 for p in m.data.polygons) for m in meshes})
    ce.keep_only([person.rig, *meshes])
    ce.face_unity(person.rig, meshes)
    ce.export(os.path.abspath(out))


if __name__ == "__main__":
    main()
