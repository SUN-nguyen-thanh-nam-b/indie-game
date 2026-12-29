"""The two body builds and the faces. A build fixes the skeleton and everything below the neck, so a garment fits every face."""

NEUTRAL_RACE = {"african": 1 / 3, "asian": 1 / 3, "caucasian": 1 / 3}
BUILDS = {
    "f": {"gender": 0.0, "age": 0.5, "muscle": 0.45, "weight": 0.45, "height": 0.56, "proportions": 0.6, "cupsize": 0.4, "firmness": 0.5},
    "m": {"gender": 1.0, "age": 0.5, "muscle": 0.55, "weight": 0.5, "height": 0.52, "proportions": 0.6, "cupsize": 0.5, "firmness": 0.5},
}
# nobody's face is blank at rest: lids a little down, the corners of the mouth a little up
AT_EASE = tuple((f"expression/units/asian/{name}", weight) for name, weight in (
    ("eye-left-closure", 0.16), ("eye-right-closure", 0.16), ("mouth-corner-puller", 0.12), ("eyebrows-left-inner-up", 0.2), ("eyebrows-right-inner-up", 0.2)))
# id: build, race, age, detail targets (path under MPFB's targets, weight; * is both sides), skin, eye colour, eyebrows and their material
FACES = {
    "linh": {"build": "f", "race": {"african": 0, "asian": 1, "caucasian": 0}, "age": 0.5, "targets": [
        ("eyes/*eye-scale-incr", 0.3), ("eyes/*eye-height2-incr", 0.3), ("eyebrows/eyebrows-angle-up", 0.35), ("eyebrows/eyebrows-trans-up", 0.35),
        ("mouth/mouth-lowerlip-volume-incr", 0.25), ("mouth/mouth-upperlip-volume-incr", 0.25), ("mouth/mouth-angles-up", 0.25), ("mouth/mouth-scale-horiz-decr", 0.2),
        ("chin/chin-width-decr", 0.5), ("chin/chin-height-decr", 0.3), ("head/head-oval", 0.4), ("nose/nose-scale-horiz-decr", 0.3), ("nose/nose-point-up", 0.2), *AT_EASE],
             "skin": "young_asian_female", "eyes": "brown", "brows": "eyebrow001", "brow_material": "chr_brow_black"},
}
HAIR = ("ponytail01",)
