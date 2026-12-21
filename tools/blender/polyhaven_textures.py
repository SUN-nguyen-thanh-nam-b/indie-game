"""Texture side of the Poly Haven import: copy each material's maps into the project and pack a URP mask.

The mask is RGBA = (metallic, occlusion, 0, smoothness). It comes from Poly Haven's ARM map
(R = ambient occlusion, G = roughness, B = metallic), from a lone roughness map, or, for an untextured
material, from its Principled BSDF values. Transparent materials (glass) get a fixed "alpha".
"""
import os
import shutil

import bpy
import numpy as np

KINDS = {"_diff_": "color", "_nor_gl_": "normal", "_arm_": "arm", "_rough_": "rough", "_roughness_": "rough"}
GLASS_ALPHA = 0.3


def material_maps(material):
    maps = {}
    for node in material.node_tree.nodes:
        if node.type != "TEX_IMAGE" or node.image is None:
            continue
        path = bpy.path.abspath(node.image.filepath)
        for marker, kind in KINDS.items():
            if marker in os.path.basename(path):
                maps[kind] = path
    return maps


def principled(material):
    return next(n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED")


def pixels(path):
    image = bpy.data.images.load(path)
    image.colorspace_settings.name = "Non-Color"
    width, height = image.size
    data = np.array(image.pixels[:], dtype=np.float32).reshape(height, width, 4)
    bpy.data.images.remove(image)
    return data


def mask_channels(material, maps):
    bsdf = principled(material)
    metal = bsdf.inputs["Metallic"].default_value
    rough = bsdf.inputs["Roughness"].default_value
    if "arm" in maps:
        arm = pixels(maps["arm"])
        return arm[..., 2], arm[..., 0], 1.0 - arm[..., 1]
    if "rough" in maps:
        roughness = pixels(maps["rough"])[..., 0]
        return np.full_like(roughness, metal), np.ones_like(roughness), 1.0 - roughness
    shape = (4, 4)
    return np.full(shape, metal), np.ones(shape), np.full(shape, 1.0 - rough)


def write_mask(material, maps, target_folder):
    metal, occlusion, smooth = mask_channels(material, maps)
    height, width = metal.shape
    mask = np.stack([metal, occlusion, np.zeros_like(metal), smooth], axis=-1).astype(np.float32)
    name = f"{material.name}_mask.png"
    image = bpy.data.images.new(name, width, height, alpha=True)
    image.colorspace_settings.name = "Non-Color"
    image.pixels.foreach_set(mask.ravel())
    image.filepath_raw = os.path.join(target_folder, name)
    image.file_format = "PNG"
    image.save()
    bpy.data.images.remove(image)
    return name


def is_transparent(material):
    method = getattr(material, "surface_render_method", None)
    return method == "BLENDED" or getattr(material, "blend_method", "OPAQUE") == "BLEND"


def export_maps(material, target_folder):
    """Copy colour and normal maps and write the mask; returns what Unity needs to build the material."""
    os.makedirs(target_folder, exist_ok=True)
    maps = material_maps(material)
    files = {}
    for kind in ("color", "normal"):
        if kind in maps:
            shutil.copyfile(maps[kind], os.path.join(target_folder, os.path.basename(maps[kind])))
            files[kind] = os.path.basename(maps[kind])
    if "color" not in maps:
        files["tint"] = [round(c, 3) for c in principled(material).inputs["Base Color"].default_value[:3]]
    files["mask"] = write_mask(material, maps, target_folder)
    if is_transparent(material):
        files["alpha"] = GLASS_ALPHA
    return files
