"""Writes the app's model: the points table chosen in notebook 04, as JSON.

Trains the same logistic regression as the notebook, on the competition data in data/ (not in this repo), and saves:
  app/TreatJar/Model/points.json      the lookup tables the C# app adds up (87 numbers, no pets)
  app/TreatJar/Model/check-pets.json  made-up pets with the Python model's answers, so the C# version can be checked

Run from the project folder:  .venv\\Scripts\\python.exe model\\export_points.py
"""
import json
from pathlib import Path

import numpy as np
import pandas as pd
from sklearn.compose import make_column_transformer
from sklearn.linear_model import LogisticRegression
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import KBinsDiscretizer, OneHotEncoder

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "app" / "TreatJar" / "Model"
NUMBERS = ["Age", "Quantity", "Fee", "PhotoAmt", "words"]
CATEGORIES = ["Type", "Breed1", "Gender", "MaturitySize", "FurLength", "Vaccinated", "Dewormed", "Sterilized", "Health"]

pets = pd.read_csv(next(ROOT.glob("data/*/train/train.csv")))
pets["words"] = pets["Description"].fillna("").str.split().str.len()
y = (pets["AdoptionSpeed"] == 4).astype(int)
X = pets[NUMBERS + CATEGORIES].copy()
X[CATEGORIES] = X[CATEGORIES].astype("category")

cut = KBinsDiscretizer(10, quantile_method="averaged_inverted_cdf")
codes = OneHotEncoder(handle_unknown="infrequent_if_exist", min_frequency=30)
model = make_pipeline(make_column_transformer((cut, NUMBERS), (codes, CATEGORIES)), LogisticRegression(C=.5, max_iter=2000)).fit(X, y)
cut, codes = (model[0].transformers_[i][1] for i in (0, 1))
weights = iter(model[-1].coef_[0])

inputs = {}
for name, edges, n in zip(NUMBERS, cut.bin_edges_, cut.n_bins_):
    # A value belongs to the last range whose start it has reached
    inputs[name] = {"starts": [float(e) for e in edges[1:-1]], "points": [float(next(weights)) for _ in range(n)]}
for i, name in enumerate(CATEGORIES):
    rare = codes.infrequent_categories_[i]
    common = [c for c in codes.categories_[i] if rare is None or c not in rare]
    inputs[name] = {"codes": {str(c): float(next(weights)) for c in common}}
    if rare is not None: inputs[name]["rare"] = float(next(weights))
assert next(weights, None) is None


def points(name, value):
    t = inputs[name]
    if "starts" in t: return t["points"][sum(value >= s for s in t["starts"])]
    return t["codes"].get(str(value), t.get("rare", 0.0))


# The average listing's points, so a reason can be "more than usual"
for name in inputs: inputs[name]["usual"] = float(np.mean([points(name, v) for v in X[name]]))

# Suggest a page above this risk: the top fifth of each group. Notebook 04 found that one shared list is crowded with
# adult dogs, so young and grown dogs and cats each get their own line.
risk = model.predict_proba(X)[:, 1]
young = X["Age"] < 6
groups = {"dog-young": (pets["Type"] == 1) & young, "dog-grown": (pets["Type"] == 1) & ~young,
          "cat-young": (pets["Type"] == 2) & young, "cat-grown": (pets["Type"] == 2) & ~young}
suggest = {name: float(np.quantile(risk[g], .8)) for name, g in groups.items()}

table = {"start": float(model[-1].intercept_[0]), "suggestAbove": suggest, "inputs": inputs}

# Made-up pets: every value drawn separately at random, so none is a real listing
rng = np.random.default_rng(12)
ranges = {"Age": (0, 180), "Quantity": (1, 8), "Fee": (0, 400), "PhotoAmt": (0, 20), "words": (0, 250), "Type": (1, 3), "Breed1": (0, 308),
          "Gender": (1, 4), "MaturitySize": (1, 5), "FurLength": (1, 4), "Vaccinated": (1, 4), "Dewormed": (1, 4), "Sterilized": (1, 4), "Health": (1, 4)}
made_up = pd.DataFrame({n: rng.integers(*ranges[n], 500) for n in NUMBERS + CATEGORIES})
# ...and every range's exact start, where an off-by-one would hide
edges = [{**made_up.iloc[0].to_dict(), n: int(s)} for n in NUMBERS for s in inputs[n]["starts"] if s == int(s)]
made_up = pd.concat([made_up, pd.DataFrame(edges)], ignore_index=True)
answers = model.predict_proba(made_up)[:, 1]
check = [{"pet": {k: int(v) for k, v in row.items()}, "risk": float(a)} for row, a in zip(made_up.to_dict("records"), answers)]

OUT.mkdir(parents=True, exist_ok=True)
(OUT / "points.json").write_text(json.dumps(table, indent=1), encoding="utf-8", newline="\n")
(OUT / "check-pets.json").write_text(json.dumps(check), encoding="utf-8", newline="\n")
print(f"{len(check)} made-up pets")
for name, g in groups.items(): print(f"{name}: {g.sum():,} listings, suggest above {suggest[name]:.3f}, {np.mean(risk[g] >= suggest[name]):.0%} suggested")
