"""The two body builds and the faces. A build fixes the skeleton and everything below the neck, so a garment fits every face."""

NEUTRAL_RACE = {"african": 1 / 3, "asian": 1 / 3, "caucasian": 1 / 3}
BUILDS = {
    "f": {"gender": 0.0, "age": 0.5, "muscle": 0.45, "weight": 0.45, "height": 0.56, "proportions": 0.6, "cupsize": 0.4, "firmness": 0.5},
    "m": {"gender": 1.0, "age": 0.5, "muscle": 0.55, "weight": 0.5, "height": 0.52, "proportions": 0.6, "cupsize": 0.5, "firmness": 0.5},
}
# id: build, race, age, detail targets (path under MPFB's targets, weight), skin, eye colour, eyebrows
FACES = {
    "linh": {"build": "f", "race": {"african": 0, "asian": 1, "caucasian": 0}, "age": 0.5, "targets": [],
             "skin": "young_asian_female", "eyes": "brown", "brows": "eyebrow001"},
}
