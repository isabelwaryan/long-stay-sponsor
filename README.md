# Treat Jar

**Sponsor a pet on the way to a new home**

An entry for Kaggle's [PetFinder.my – AI Fur Good](https://www.kaggle.com/competitions/petfinder-ai-fur-good) hackathon
(deadline February 28, 2027): a low-cost fundraising system for pet rescues, with machine learning doing real work
under the hood.

## The idea

Some rescued dogs and cats wait much longer than others for a home, and every extra month costs their rescuers food
and vet care. This project:

1. **Predicts which pets are likely to wait longest**, using PetFinder.my's historical adoption data (a classical
   model, cheap enough to run in the browser).
2. **Gives those pets a "sponsor my stay" page** with a monthly care cost, so donors can fund the animals who need it
   most. Payments are simulated (sandbox) for the competition.
3. **Matches donors to pets they're likely to care about** with a simple recommender.
4. **Offers rescuers a photo tip** (a light touch of photo-quality scoring) so each pet's page makes the best first
   impression.

A question I was curious about along the way: do happy or sad pet descriptions do better? In this data, neither: calm,
even-toned descriptions went with the fewest long waits. The data measures how fast pets were adopted, not donations, so
which kind of story makes people *give* is still open.

## How the sponsor pages should feel

Warm and hopeful. Each page is about one pet, with a good photo, a bit of personality, and a small, clear way to help.
Progress is easy to see, and sponsors hear the good news when their pet goes home.

## Status

- [x] Project folder, Python environment, `.gitignore`
- [x] GitHub repository
- [x] Data downloaded (kept out of this repo: the competition rules don't allow redistributing it)
- [x] Exploration: [which pets wait longest?](notebooks/01-who-waits-longest.ipynb)
- [x] [Do happy or sad descriptions work better?](notebooks/02-happy-or-sad.ipynb)
- [x] [A baseline, then the first model](notebooks/03-first-model.ipynb)
- [x] [Tuning, error analysis and choosing the model for the app](notebooks/04-choosing-the-model.ipynb)
- [x] [Sponsor page mockup](mockups/sponsor-page.html) (a made-up pet; open the file in a browser)
- [x] [Rescue page mockup](mockups/rescue-pets.html): the pet list, its suggestions and their reasons
- [x] [Page editor mockup](mockups/page-editor.html): photo, story and monthly goal, with a live preview
- [x] [Web app](app/TreatJar): the pet list with the model's suggestions, adding a pet, a page editor with a live preview, a care cost calculator, and public sponsor pages with a pretend checkout
  - Three sample pages keep the same addresses and start their jars over each day: `/Meet/biscuit`, `/Meet/maple` and `/Meet/poppy`
  - Ready for hosting: https only, limits on uploads and repeated requests, and practice rescues cleared after a day. It keeps everything in memory, so run one instance
- [x] Hosting: [treatjar.moon-data.com](https://treatjar.moon-data.com) (Azure App Service)
- [x] QR codes: a card to print for each pet, made in the app with [QRCoder](https://github.com/codebude/QRCoder) (MIT), so nothing is sent to another company
- [ ] Cost estimate per 1,000 users
- [ ] Kaggle notebook, writeup and demo video

## Running it

```powershell
python -m venv .venv
.venv\Scripts\python.exe -m pip install -r requirements.txt
```

The competition data is not included. Join the competition on Kaggle, accept its rules, then download the data into
`data/` (instructions to follow).

### The web app

ASP.NET Core on .NET 10. It needs no Python and no competition data: the model is a 3 KB table of points.

```powershell
dotnet run --project app/TreatJar                   # then open http://localhost:5350
dotnet run --project app/TreatJar -- check-model    # compares the C# scores with the Python model's
```

`model/export_points.py` retrains the model from the competition data and writes that table, along with made-up pets for
the check.

The cost calculator uses only the rescue's own prices ("a $45 bag lasts three weeks"). National averages for dogs and cats are shown
for comparison, with their sources, and are never added in.

## Rules this project follows

- No scraping or automated requests to the live PetFinder.my website; only the historical datasets on Kaggle.
- No competition data, API keys or passwords in this repository.

## License

MIT for the code (see `LICENSE`), as the competition asks of winning entries.
