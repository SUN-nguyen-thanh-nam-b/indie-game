"""Room props, one FBX per prop id, each joined into one mesh with its floor centre on the origin.

blender -b --factory-startup -P tools/blender/build_props.py -- Assets/Game/Art/Models/Props

The bookshelf is a frame around the library's ten drawers: columns at x = -2.4 .. 2.4 (0.6 m wide),
drawer bands at 0.4-0.6 m and 1.2-1.4 m; books fill every other space.
"""
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import blender_common as bc  # noqa: E402
import props_cloth  # noqa: E402
import props_clutter  # noqa: E402
import props_fixtures  # noqa: E402
import props_furniture  # noqa: E402
import props_household  # noqa: E402
import props_mess  # noqa: E402
import props_nursery  # noqa: E402
import props_overgrowth  # noqa: E402
import props_parlor  # noqa: E402
import props_rugs  # noqa: E402
import props_service_fixtures  # noqa: E402
import props_variants  # noqa: E402
import props_victorian  # noqa: E402
import props_windows  # noqa: E402
import unity_space as us  # noqa: E402

WOOD = "wood_dark"
T = 0.02
SHELF_DEPTH = 0.5
COLUMNS = (-2.4, -1.2, 0.0, 1.2, 2.4)
HALF_COLUMN = 0.3
INNER = 2.7
BANDS = ((0.4, 0.6), (1.2, 1.4))
BOOK_COLOURS = ("leather", "leather", "leather", "fabric_velvet", "wool_herringbone", "fabric_jacquard")


def books(name, x_from, x_to, floor, ceiling, rng):
    parts, x = [], x_from + 0.005
    while x < x_to - 0.03:
        width = min(rng.uniform(0.025, 0.06), x_to - 0.005 - x)
        height = (ceiling - floor) * rng.uniform(0.68, 0.92)
        depth = rng.uniform(0.18, 0.24)
        center = (x + width / 2, floor + height / 2, -SHELF_DEPTH / 2 + T + depth / 2)
        parts.append(us.box(f"{name}_{len(parts)}", (width * 0.96, height, depth), center, rng.choice(BOOK_COLOURS), bevel=0.0))
        x += width
    return parts


def gaps():
    edges = [-INNER] + [edge for c in COLUMNS for edge in (c - HALF_COLUMN, c + HALF_COLUMN)] + [INNER]
    return [(edges[i], edges[i + 1]) for i in range(0, len(edges) - 1, 2) if edges[i + 1] - edges[i] > 0.05]


def bookshelf():
    rng = random.Random(7)
    parts = [
        us.box("EndL", (0.04, 2.0, SHELF_DEPTH), (-INNER - 0.02, 1.0, 0.0), WOOD),
        us.box("EndR", (0.04, 2.0, SHELF_DEPTH), (INNER + 0.02, 1.0, 0.0), WOOD),
        us.box("Back", (2 * INNER, 2.0, T), (0.0, 1.0, -SHELF_DEPTH / 2 + T / 2), WOOD),
    ]
    boards = [0.0, BANDS[0][0] - T, BANDS[0][1], BANDS[1][0] - T, BANDS[1][1], 2.0 - T]
    parts += [us.box(f"Board{i}", (2 * INNER, T, SHELF_DEPTH), (0.0, y + T / 2, 0.0), WOOD) for i, y in enumerate(boards)]
    parts += [us.box("Plinth", (2 * INNER + 0.08, 0.08, SHELF_DEPTH + 0.02), (0.0, 0.04, 0.0), WOOD, bevel=0.01),
              us.box("Cornice", (2 * INNER + 0.1, 0.06, SHELF_DEPTH + 0.03), (0.0, 1.97, 0.0), WOOD, bevel=0.012)]
    parts += [us.box(f"Pilaster{i}", (0.05, 1.86, 0.02), (x, 1.0, SHELF_DEPTH / 2 - 0.005), WOOD, bevel=0.008)
              for i, x in enumerate((-INNER, INNER))]
    for level, (floor, ceiling) in enumerate(((T, BANDS[0][0] - T), (BANDS[0][1] + T, BANDS[1][0] - T), (BANDS[1][1] + T, 2.0 - T))):
        parts += books(f"Row{level}", -INNER, INNER, floor, ceiling, rng)
    for band, (floor, ceiling) in enumerate(BANDS):
        for i, (x_from, x_to) in enumerate(gaps()):
            parts += [us.box(f"Divider{band}{i}{side}", (T, ceiling - floor, SHELF_DEPTH), (x, (floor + ceiling) / 2, 0.0), WOOD)
                      for side, x in (("L", x_from + T / 2), ("R", x_to - T / 2))]
            parts += books(f"Gap{band}{i}", x_from + T, x_to - T, floor, ceiling, rng)
    for part in parts:
        if part.active_material.name != WOOD:
            part.active_material["soft"] = True
    return parts


MODELS = {**props_furniture.MODELS, **props_fixtures.MODELS, **props_victorian.MODELS, **props_household.MODELS, **props_clutter.MODELS, **props_windows.MODELS,
          **props_nursery.MODELS, **props_parlor.MODELS, **props_variants.MODELS,
          **props_overgrowth.MODELS, **props_rugs.MODELS, **props_cloth.MODELS, **props_service_fixtures.MODELS, **props_mess.MODELS, "bookshelf": bookshelf}

if __name__ == "__main__":
    folder = bc.output_path()
    only = set(sys.argv[sys.argv.index("--") + 2:])
    for prop, build in MODELS.items():
        if only and prop not in only:
            continue
        bc.reset_scene()
        bc.join(prop, build())
        bc.export_fbx(os.path.join(folder, f"{prop}.fbx"))
