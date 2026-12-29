"""The wardrobe's materials by name, from outfit_palette.json. Unity builds its own from the same file."""
import json
import os

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))
MAPS = os.path.abspath(os.path.join(HERE, "../../../Assets/Game/Art/Textures/characters"))

with open(os.path.join(HERE, "outfit_palette.json"), encoding="utf-8") as palette:
    _data = json.load(palette)
FABRICS = {fabric["name"]: fabric for fabric in _data["fabrics"]}
MATERIALS = {material["name"]: material for material in _data["materials"]}


LINH = "#D8931F"


def tile(name):
    return FABRICS[MATERIALS[name]["fabric"]]["tile"]


def shown(entry):
    """The wearer's colours are Unity's business; pictures from Blender show Linh's."""
    return [c * entry.get("shade", 1) for c in linear(LINH)] if entry["color"] == "wearer" else linear(entry["color"])


def linear(color):
    channels = [int(color[i:i + 2], 16) / 255 for i in (1, 3, 5)]
    return [c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4 for c in channels]


def _picture(tree, path, color_space):
    node = tree.nodes.new("ShaderNodeTexImage")
    node.image = bpy.data.images.load(path, check_existing=True)
    node.image.colorspace_settings.name = color_space
    node.image.alpha_mode = "CHANNEL_PACKED"
    return node


def _cut_out(tree, alpha, shader):
    step = tree.nodes.new("ShaderNodeMath")
    step.operation = "GREATER_THAN"
    step.inputs[1].default_value = 0.4
    tree.links.new(alpha, step.inputs[0])
    tree.links.new(step.outputs[0], shader.inputs["Alpha"])


def material(name):
    """A preview of what Unity shows: grey map times colour, smoothness in alpha, normal map."""
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    entry = MATERIALS[name]
    fabric = FABRICS[entry["fabric"]]
    made = bpy.data.materials.new(name)
    made.use_nodes = True
    made.use_fake_user = True
    tree = made.node_tree
    shader = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
    grey = _picture(tree, os.path.join(MAPS, fabric["map"] + "_Color.png"), "sRGB")
    tint = tree.nodes.new("ShaderNodeMix")
    tint.data_type, tint.blend_type = "RGBA", "MULTIPLY"
    tint.inputs[0].default_value = 1
    tint.inputs[7].default_value = (*shown(entry), 1)
    tree.links.new(grey.outputs["Color"], tint.inputs[6])
    tree.links.new(tint.outputs[2], shader.inputs["Base Color"])
    if fabric["bump"] == 0:
        shader.inputs["Roughness"].default_value = 1 - fabric["smoothness"]
        if fabric.get("cutout"):
            _cut_out(tree, grey.outputs["Alpha"], shader)
        return made
    rough = tree.nodes.new("ShaderNodeMath")
    rough.operation = "MULTIPLY_ADD"
    rough.inputs[1].default_value, rough.inputs[2].default_value = -fabric["smoothness"], 1
    tree.links.new(grey.outputs["Alpha"], rough.inputs[0])
    tree.links.new(rough.outputs[0], shader.inputs["Roughness"])
    bump = tree.nodes.new("ShaderNodeNormalMap")
    bump.inputs["Strength"].default_value = fabric["bump"]
    tree.links.new(_picture(tree, os.path.join(MAPS, fabric["map"] + "_Normal.png"), "Non-Color").outputs["Color"], bump.inputs["Color"])
    tree.links.new(bump.outputs["Normal"], shader.inputs["Normal"])
    return made
