"""The two body builds and the faces. A build fixes the skeleton and everything below the neck, so a garment fits every face."""

NEUTRAL_RACE = {"african": 1 / 3, "asian": 1 / 3, "caucasian": 1 / 3}
BUILDS = {
    "f": {"gender": 0.0, "age": 0.5, "muscle": 0.45, "weight": 0.45, "height": 0.56, "proportions": 0.6, "cupsize": 0.4, "firmness": 0.5},
    "m": {"gender": 1.0, "age": 0.5, "muscle": 0.55, "weight": 0.5, "height": 0.52, "proportions": 0.6, "cupsize": 0.5, "firmness": 0.5},
}


def at_ease(race, smile=0.12, brows=0.2):
    """Nobody's face is blank at rest: lids a little down, the corners of the mouth a little up."""
    return [(f"expression/units/{race}/{name}", weight) for name, weight in (
        ("eye-left-closure", 0.16), ("eye-right-closure", 0.16), ("mouth-corner-puller", smile), ("eyebrows-left-inner-up", brows),
        ("eyebrows-right-inner-up", brows))]


# id: build, race, age, detail targets (path under MPFB's targets, weight; * is both sides), skin, eye colour, eyebrows and their material
FACES = {
    "linh": {"build": "f", "race": {"african": 0, "asian": 1, "caucasian": 0}, "age": 0.5, "targets": [
        ("eyes/*eye-scale-incr", 0.3), ("eyes/*eye-height2-incr", 0.3), ("eyebrows/eyebrows-angle-up", 0.35), ("eyebrows/eyebrows-trans-up", 0.35),
        ("mouth/mouth-lowerlip-volume-incr", 0.25), ("mouth/mouth-upperlip-volume-incr", 0.25), ("mouth/mouth-angles-up", 0.25),
        ("mouth/mouth-scale-horiz-decr", 0.2),
        ("chin/chin-width-decr", 0.5), ("chin/chin-height-decr", 0.3), ("head/head-oval", 0.4), ("nose/nose-scale-horiz-decr", 0.3),
        ("nose/nose-point-up", 0.2), *at_ease("asian")],
             "skin": "young_asian_female", "eyes": "brown", "brows": "eyebrow001", "brow_material": "chr_brow_black"},
    "marta": {"build": "f", "race": {"african": 0, "asian": 0, "caucasian": 1}, "age": 0.72, "targets": [
        ("cheek/*cheek-bones-incr", 0.5), ("cheek/*cheek-volume-incr", 0.2), ("cheek/*cheek-trans-down", 0.4), ("eyes/*eye-bag-incr", 0.55),
        ("eyes/*eye-scale-incr", 0.4), ("eyes/*eye-corner2-down", 0.2), ("eyebrows/eyebrows-trans-up", 0.55), ("eyebrows/eyebrows-trans-backward", 0.5),
        ("mouth/mouth-laugh-lines-in", 0.65), ("mouth/mouth-angles-up", 0.35), ("mouth/mouth-lowerlip-volume-incr", 0.45),
        ("mouth/mouth-upperlip-volume-incr", 0.45), ("nose/nose-scale-horiz-decr", 0.35), ("nose/nose-volume-decr", 0.25),
        ("chin/chin-width-decr", 0.6), ("chin/chin-bones-decr", 0.4), ("neck/neck-double-incr", 0.3), *at_ease("caucasian", 0.2, 0.55)],
              "skin": "middleage_caucasian_female",
              "paint": {"older": ("old_caucasian_female", 0.54), "lines": 0.75, "flush": 0.16, "lips": (0.96, 0.86, 0.88), "scalp": (0.9, 0.84, 0.78)},
              "hairline": ((0, 0.047, 0.073, 0.095, 0.114, 0.136, 0.156, 0.199, 0.238, 0.326),
                           (0.781, 0.779, 0.794, 0.818, 0.833, 0.812, 0.812, 0.842, 0.866, 0.856)),
              "eyes": "grey", "brows": "eyebrow010", "mouth": ((0.008, 0), (-0.006, 0), (-0.018, -0.004)), "brow_material": "chr_brow_ash"},
    "amara": {"build": "f", "race": {"african": 1, "asian": 0, "caucasian": 0}, "age": 0.55, "targets": [
        ("head/head-oval", 0.5), ("head/head-scale-vert-incr", 0.2), ("cheek/*cheek-bones-incr", 0.5), ("cheek/*cheek-volume-decr", 0.2),
        ("mouth/mouth-lowerlip-volume-incr", 0.4), ("mouth/mouth-upperlip-volume-incr", 0.4), ("mouth/mouth-angles-up", 0.2), ("nose/nose-width3-incr", 0.3),
        ("eyes/*eye-scale-incr", 0.35), ("eyes/*eye-corner2-up", 0.3), ("eyebrows/eyebrows-trans-up", 0.5), ("chin/chin-width-decr", 0.5),
        ("chin/chin-bones-decr", 0.3), *at_ease("african", 0.16, 0.45)],
              "skin": "young_african_female", "paint": {"warm": 0.8, "gain": (1.27, 1.36, 1.27), "lips": (1.10, 0.94, 1.02), "fade": 0.75},
              "hairline": ((0, 0.042, 0.069, 0.101, 0.119, 0.136, 0.158, 0.203, 0.227, 0.324),
                           (0.787, 0.791, 0.803, 0.824, 0.819, 0.807, 0.807, 0.841, 0.857, 0.84)),
              "eyes": "brown", "brows": "eyebrow001", "mouth": ((0.008, 0), (-0.006, 0), (-0.018, -0.004)), "brow_material": "chr_brow_amara"},
    "tomas": {"build": "m", "race": {"african": 0, "asian": 0, "caucasian": 1}, "age": 0.58, "targets": [
        ("head/head-rectangular", 0.35), ("head/head-scale-horiz-decr", 0.2), ("nose/nose-hump-incr", 0.5), ("nose/nose-scale-depth-incr", 0.35),
        ("nose/nose-point-down", 0.2),
        ("chin/chin-jaw-drop-incr", 0.3), ("chin/chin-prominent-incr", 0.3), ("chin/chin-bones-incr", 0.4), ("cheek/*cheek-volume-decr", 0.3),
        ("eyes/*eye-scale-incr", 0.2), ("eyebrows/eyebrows-trans-down", 0.2), ("mouth/mouth-lowerlip-volume-incr", 0.2),
        ("mouth/mouth-scale-horiz-decr", 0.3), *at_ease("caucasian", 0.12, 0.4)],
              "skin": "young_caucasian_male2",
              "paint": {"older": ("old_caucasian_male", 0.25), "lines": 0.4, "gain": (0.90, 0.86, 0.80), "stubble": 0.4,
                        "lips": (0.85, 0.95, 0.92), "scalp": (0.75, 0.6, 0.5),
                        "parting": ((0.763, 0.539), (0.758, 0.543), (0.737, 0.554), (0.714, 0.570), (0.693, 0.592), (0.674, 0.624), (0.667, 0.641))},
              "hairline": ((0, 0.063, 0.082, 0.1, 0.114, 0.136, 0.156, 0.198, 0.232, 0.328),
                           (0.77, 0.77, 0.781, 0.808, 0.833, 0.814, 0.815, 0.854, 0.881, 0.871)),
              "eyes": "brownlight", "brows": "eyebrow008", "mouth": ((0.008, 0), (-0.006, 0), (-0.019, -0.006)), "brow_material": "chr_brow_tomas"},
    "kofi": {"build": "m", "race": {"african": 1, "asian": 0, "caucasian": 0}, "age": 0.52, "targets": [
        ("head/head-round", 0.5), ("head/head-square", 0.3), ("head/head-scale-vert-decr", 0.2), ("cheek/*cheek-volume-incr", 0.4),
        ("mouth/mouth-angles-up", 0.4),
        ("eyes/*eye-scale-incr", 0.2), ("nose/nose-scale-horiz-incr", 0.2), ("eyebrows/eyebrows-trans-up", 0.2), *at_ease("african", 0.28, 0.3)],
             "skin": "young_african_male", "paint": {"warm": 0.95, "gain": (1.46, 1.51, 1.44), "lips": (1.10, 0.95, 1.0), "fade": 0.42},
             "hairline": ((0, 0.059, 0.069, 0.091, 0.109, 0.123, 0.141, 0.163, 0.193, 0.217, 0.328),
                          (0.75, 0.759, 0.773, 0.809, 0.841, 0.82, 0.809, 0.81, 0.851, 0.878, 0.868)),
             "eyes": "brown", "brows": "eyebrow012", "mouth": ((0.008, 0), (-0.006, 0), (-0.018, -0.004)), "brow_material": "chr_brow_kofi"},
    "henrik": {"build": "m", "race": {"african": 0, "asian": 0, "caucasian": 1}, "age": 0.78, "targets": [
        ("head/head-age-incr", 0.4), ("eyes/*eye-bag-incr", 0.5), ("eyes/*eye-push2-in", 0.4), ("nose/nose-scale-vert-incr", 0.4),
        ("nose/nose-scale-horiz-incr", 0.4),
        ("nose/nose-point-width-incr", 0.4), ("ears/*ear-scale-incr", 0.3), ("mouth/mouth-upperlip-volume-decr", 0.3), ("eyebrows/eyebrows-trans-down", 0.2),
        ("eyebrows/eyebrows-angle-down", 0.2), ("neck/neck-double-incr", 0.3), *at_ease("caucasian", 0.2, 0.3)],
               "skin": "middleage_caucasian_male",
               "paint": {"older": ("old_caucasian_male", 0.85), "lines": 0.9, "flush": 0.45, "lips": (0.9, 1, 0.98), "scalp": (0.95, 0.93, 0.9)},
               "hairline": ((0, 0.03, 0.053, 0.071, 0.091, 0.108, 0.12, 0.139, 0.157, 0.182, 0.21, 0.233, 0.328),
                            (0.774, 0.768, 0.761, 0.767, 0.792, 0.828, 0.835, 0.818, 0.818, 0.84, 0.862, 0.876, 0.868)),
               "eyes": "lightblue", "brows": "eyebrow012", "mouth": ((0.008, 0), (-0.006, 0), (-0.018, -0.004)), "brow_material": "chr_brow_grey"},
}
