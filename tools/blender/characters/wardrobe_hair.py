"""Hair styles, each fitted to the face of the one person who wears it."""
import hair_short
import hair_solid
from character_builds import FACES
from hair_ponytail import ponytail
from hair_scalp import scalp_of
from wardrobe_accessories import Skull


def for_face(face, build, style):
    def made(person, hat=False):
        return build(style, person, scalp_of(face, person.build, Skull(person), hat))
    return made


STYLES = {
    "hair_ponytail": lambda p, hat=False: ponytail(p, "chr_hair_ponytail_black", Skull(p), hat),
    "hair_short_marta": for_face("marta", hair_short.short, hair_short.Layered),
    "hair_braids": for_face("amara", hair_solid.solid, hair_solid.Braided),
    "hair_cropped": for_face("kofi", hair_solid.solid, hair_solid.Cropped),
    "hair_parted": for_face("tomas", hair_short.short, hair_short.Parted),
    "hair_silver": for_face("henrik", hair_short.short, hair_short.CombedBack),
}
HAIR = {**STYLES, **{item + ":underhat": lambda p, style=style: style(p, hat=True) for item, style in STYLES.items()}}
OWNER = {"hair_ponytail": "linh", "hair_short_marta": "marta", "hair_braids": "amara", "hair_parted": "tomas", "hair_cropped": "kofi", "hair_silver": "henrik"}
HAIR_BUILD = {item: FACES[owner]["build"] for item, owner in OWNER.items()}
