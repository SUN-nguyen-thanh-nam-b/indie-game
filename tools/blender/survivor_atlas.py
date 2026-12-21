"""The survivor's 2x2 atlas, painted from the CC0 `fabric` and `leather` textures.

Top row: jacket | trousers (tinted fabric). Bottom row: leather (shoes, hair) | plain skin.
Written to Assets/Game/Art/Textures/survivor/survivor_atlas.png; TILES gives each tile's UV origin.
"""
import os

import bpy
import numpy as np

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
TEXTURES = os.path.join(ROOT, "Assets", "Game", "Art", "Textures")
ATLAS = os.path.join(TEXTURES, "survivor", "survivor_atlas.png")
TILE = 512
TILES = {"jacket": (0.0, 0.5), "trousers": (0.5, 0.5), "leather": (0.0, 0.0), "skin": (0.5, 0.0)}


def paint_atlas():
    def load(role, tint):
        name = next(f for f in os.listdir(os.path.join(TEXTURES, role)) if f.endswith("_Color.jpg"))
        image = bpy.data.images.load(os.path.join(TEXTURES, role, name))
        image.scale(TILE, TILE)
        return np.array(image.pixels[:]).reshape(TILE, TILE, 4)[:, :, :3] * np.array(tint)

    rng = np.random.default_rng(3)
    skin = np.ones((TILE, TILE, 3)) * np.array((0.72, 0.55, 0.45)) * rng.uniform(0.95, 1.0, (TILE, TILE, 1))
    tiles = {
        "jacket": load("fabric", (0.55, 0.5, 0.36)), "trousers": load("fabric", (0.3, 0.32, 0.4)),
        "leather": load("leather", (0.7, 0.6, 0.5)), "skin": skin,
    }
    atlas = np.ones((2 * TILE, 2 * TILE, 4))
    for key, (u, v) in TILES.items():
        x, y = int(u * 2 * TILE), int(v * 2 * TILE)
        atlas[y:y + TILE, x:x + TILE, :3] = np.clip(tiles[key], 0.0, 1.0)
    os.makedirs(os.path.dirname(ATLAS), exist_ok=True)
    image = bpy.data.images.new("survivor_atlas", 2 * TILE, 2 * TILE)
    image.pixels = atlas.flatten()
    image.filepath_raw = ATLAS
    image.file_format = "PNG"
    image.save()
    print(f"painted {ATLAS}")
