"""Abandoned-house mess: dirt, sand, coal, sacks, rubble, broken planks and crockery, dead leaves, toppled furniture.

Unity space, floor centre on the origin, front towards +Z. Low pieces (< 0.3 m) are clutter without colliders and stay
under 1,500 triangles; sacks, rubble, the fallen beam and toppled furniture are solid. Piles are low-poly spheres with
their lower half flattened and their surface jittered; small low-poly clods give the edges the wear colours need.
"""
import math
import random

import bpy
from mathutils import Matrix

import props_furniture
import unity_space as us

WOOD = "wood_dark"
COAL = ("coal", (0.03, 0.03, 0.035))
LEAF = ("dead_leaf", (0.22, 0.13, 0.05))


def mound(name, radius, height, center, spec, seed, segments=(14, 10), rough=0.12):
    """A pile: a sphere squashed to `height`, its lower half pressed flat onto the floor, its top bell-shaped and jittered."""
    obj = us.ball(name, radius, center, spec, scale=(1.0, height / radius, 1.0), segments=segments)
    rng = random.Random(seed)
    for vertex in obj.data.vertices:
        if vertex.co.z <= 0.0:
            vertex.co.z = 0.0
            continue
        reach = min(1.0, math.hypot(vertex.co.x, vertex.co.y) / radius)
        spread = 1.0 + rng.uniform(-rough, rough)
        vertex.co.x *= spread
        vertex.co.y *= spread
        vertex.co.z = height * (1.0 - reach * reach) ** 1.6 * (1.0 + rng.uniform(-rough, rough))
    return obj


def lumps(name, count, reach, sizes, spec, seed, floor=0.0):
    """Low-poly lumps scattered within `reach` of the centre: clods, pebbles, coal."""
    rng = random.Random(seed)
    parts = []
    for i in range(count):
        angle, distance, size = rng.uniform(0, math.tau), reach * math.sqrt(rng.random()), rng.uniform(*sizes)
        x, z = distance * math.cos(angle), distance * math.sin(angle)
        parts.append(us.ball(f"{name}{i}", size, (x, floor + size * 0.6, z), spec, scale=(1.0, rng.uniform(0.6, 0.9), rng.uniform(0.8, 1.2)),
                             segments=(5, 3)))
    return parts


def tie(name, radius, center, axis="y"):
    return us.ring(name, radius, 0.012, center, "linen", axis=axis, segments=(12, 4))


def sack(name, size, center, seed, slump=0.06):
    """A burlap sack lying or standing: a jittered sphere stretched to `size`."""
    w, h, d = size
    obj = us.ball(name, w / 2, center, "burlap", scale=(1.0, h / w, d / w), segments=(12, 8))
    rng = random.Random(seed)
    for vertex in obj.data.vertices:
        spread = 1.0 + rng.uniform(-slump, slump)
        vertex.co.x *= spread
        vertex.co.y *= spread
    return obj


def topple(parts, angle):
    """Turn the parts on their side around Unity Z, then put them back on the floor."""
    turn = Matrix.Rotation(angle, 4, "Y")
    for part in parts:
        part.matrix_world = turn @ part.matrix_world
    return us.settle(parts)


def dirt_pile():
    return us.settle([mound("Pile", 0.38, 0.18, (0.0, 0.0, 0.0), "soil", 1)] + lumps("Clod", 7, 0.5, (0.025, 0.05), "soil", 2))


def sand_pile():
    return us.settle([mound("Pile", 0.42, 0.2, (0.0, 0.0, 0.0), "sand", 3, rough=0.05)] + lumps("Pebble", 4, 0.45, (0.015, 0.025), "stone", 4))


def dirt_patch():
    return us.settle([mound("Patch", 0.55, 0.02, (0.0, 0.0, 0.0), "soil", 5, segments=(14, 4), rough=0.25)]
                     + lumps("Clod", 5, 0.5, (0.015, 0.03), "soil", 6))


def coal_spill():
    return us.settle([mound("Dust", 0.3, 0.05, (0.0, 0.0, 0.0), "soil", 7, segments=(10, 4))] + lumps("Coal", 14, 0.35, (0.025, 0.045), COAL, 8))


def sack_torn():
    parts = [sack("Sack", (0.6, 0.24, 0.42), (0.0, 0.12, -0.08), 9, slump=0.12),
             mound("Grain", 0.26, 0.04, (0.05, 0.0, 0.2), "sand", 10, segments=(10, 4), rough=0.2),
             tie("Tie", 0.05, (-0.3, 0.12, -0.08), axis="x")]
    return us.settle(parts + lumps("Grain", 6, 0.3, (0.01, 0.02), "sand", 11))


def plaster_chunks():
    rng = random.Random(12)
    parts = [mound("Dust", 0.32, 0.02, (0.0, 0.0, 0.0), "rubble", 13, segments=(10, 4), rough=0.25)]
    for i in range(10):
        w, d = rng.uniform(0.05, 0.16), rng.uniform(0.04, 0.12)
        parts.append(us.turned_box(f"Chunk{i}", (w, rng.uniform(0.015, 0.03), d), (rng.uniform(-0.3, 0.3), 0.02, rng.uniform(-0.25, 0.25)),
                                   "wall_plaster" if i % 3 else "rubble", pitch=rng.uniform(-0.3, 0.3), yaw=rng.uniform(0, math.pi), bevel=0.0))
    return us.settle(parts)


def broken_planks():
    rng = random.Random(14)
    parts = []
    for i, (length, x, z, yaw) in enumerate(((1.0, 0.0, -0.1, 0.1), (0.75, -0.1, 0.12, -0.35), (0.6, 0.2, 0.05, 0.9), (0.45, -0.25, -0.2, 1.4))):
        parts.append(us.turned_box(f"Plank{i}", (length, 0.022, 0.11), (x, 0.012 + i * 0.022, z), WOOD, pitch=rng.uniform(-0.05, 0.05), yaw=yaw))
        parts.append(us.turned_box(f"Splinter{i}", (0.12, 0.012, 0.03), (x + length / 2 * math.cos(yaw), 0.012 + i * 0.022, z - length / 2 * math.sin(yaw)),
                                   WOOD, yaw=yaw + 0.3, bevel=0.0))
    return us.settle(parts)


def broken_crockery():
    rng = random.Random(15)
    parts = [us.cone("BowlHalf", 0.06, 0.1, 0.06, (0.0, 0.03, 0.0), "porcelain", segments=10)]
    for i in range(9):
        parts.append(us.turned_box(f"Shard{i}", (rng.uniform(0.03, 0.07), 0.006, rng.uniform(0.02, 0.05)),
                                   (rng.uniform(-0.25, 0.25), 0.004, rng.uniform(-0.2, 0.2)), "porcelain", yaw=rng.uniform(0, math.pi), bevel=0.0))
    return us.settle(parts)


def dead_leaves():
    rng = random.Random(16)
    parts = [mound("Litter", 0.3, 0.012, (0.0, 0.0, 0.0), "soil", 17, segments=(10, 3), rough=0.3)]
    for i in range(22):
        parts.append(us.turned_box(f"Leaf{i}", (0.06, 0.003, 0.035), (rng.uniform(-0.35, 0.35), 0.01 + rng.uniform(0, 0.02), rng.uniform(-0.3, 0.3)),
                                   LEAF, pitch=rng.uniform(-0.4, 0.4), yaw=rng.uniform(0, math.pi), bevel=0.0))
    return us.settle(parts)


def sack_full():
    return us.settle([sack("Sack", (0.48, 0.66, 0.4), (0.0, 0.33, 0.0), 18),
                      us.cone("Neck", 0.09, 0.05, 0.12, (0.0, 0.68, 0.0), "burlap", segments=8),
                      tie("Tie", 0.065, (0.0, 0.7, 0.0))])


def sack_slumped():
    return us.settle([sack("Sack", (0.62, 0.42, 0.46), (0.0, 0.21, 0.0), 19, slump=0.1),
                      us.cone("Neck", 0.08, 0.04, 0.1, (0.24, 0.38, 0.0), "burlap", segments=8),
                      tie("Tie", 0.055, (0.24, 0.4, 0.0))])


def sack_stack():
    spots = ((-0.31, 0.15, 0.0, 20), (0.31, 0.15, 0.0, 21), (0.0, 0.44, 0.0, 22))
    parts = []
    for i, (x, y, z, seed) in enumerate(spots):
        parts.append(sack(f"Sack{i}", (0.62, 0.3, 0.46), (x, y, z), seed))
        parts.append(tie(f"Tie{i}", 0.06, (x + 0.3, y, z), axis="x"))
    return us.settle(parts)


def rubble_pile():
    rng = random.Random(23)
    parts = [mound("Pile", 0.5, 0.26, (0.0, 0.0, 0.0), "rubble", 24, rough=0.18)]
    for i in range(10):
        angle, distance = rng.uniform(0, math.tau), rng.uniform(0.1, 0.5)
        parts.append(us.turned_box(f"Brick{i}", (0.22, 0.07, 0.1), (distance * math.cos(angle), 0.05 + rng.uniform(0, 0.25) * (1 - distance), distance * math.sin(angle)),
                                   "rubble", pitch=rng.uniform(-0.5, 0.5), yaw=rng.uniform(0, math.pi)))
    return us.settle(parts + lumps("Chunk", 8, 0.55, (0.02, 0.05), "wall_plaster", 25))


def fallen_beam():
    rise = math.radians(26.0)
    parts = [us.rolled_box("Beam", (2.2, 0.17, 0.17), (0.0, 1.1 * math.sin(rise), 0.0), WOOD, roll=rise, bevel=0.01)]
    parts += [us.rolled_box(f"Splinter{i}", (0.25, 0.03, 0.04), (1.05 + 0.1 * i, 1.0 + 0.04 * i, 0.04 * (i - 1)), WOOD, roll=rise + 0.4 * (i - 1), bevel=0.0)
              for i in range(3)]
    parts.append(us.turned_box("Plaster", (0.35, 0.02, 0.2), (-0.9, 0.01, 0.12), "wall_plaster", yaw=0.4, bevel=0.0))
    return us.settle(parts)


def chair_toppled():
    return topple(props_furniture.chair(), math.radians(90.0))


def stool_toppled():
    parts = [us.rod("Seat", 0.17, 0.04, (0.0, 0.45, 0.0), WOOD, segments=14)]
    for i in range(3):
        angle = i * math.tau / 3
        x, z = 0.12 * math.cos(angle), 0.12 * math.sin(angle)
        parts.append(us.turned_box(f"Leg{i}", (0.035, 0.45, 0.035), (x, 0.22, z), WOOD, pitch=0.08 * math.sin(angle), yaw=angle))
    parts.append(us.ring("Stretcher", 0.13, 0.01, (0.0, 0.15, 0.0), WOOD, segments=(14, 4)))
    bpy.context.view_layer.update()
    return topple(parts, math.radians(-100.0))


MODELS = {
    "dirt_pile": dirt_pile, "sand_pile": sand_pile, "dirt_patch": dirt_patch, "coal_spill": coal_spill, "sack_torn": sack_torn,
    "plaster_chunks": plaster_chunks, "broken_planks": broken_planks, "broken_crockery": broken_crockery, "dead_leaves": dead_leaves,
    "sack_full": sack_full, "sack_slumped": sack_slumped, "sack_stack": sack_stack, "rubble_pile": rubble_pile, "fallen_beam": fallen_beam,
    "chair_toppled": chair_toppled, "stool_toppled": stool_toppled,
}
