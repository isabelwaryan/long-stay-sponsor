# Treat Jar

**Sponsor a pet on the way to a new home**

An entry for Kaggle's [PetFinder.my – AI Fur Good](https://www.kaggle.com/competitions/petfinder-ai-fur-good) hackathon
(deadline February 28, 2027): a low-cost fundraising system for pet rescues, with machine learning doing real work
under the hood.

## The idea

Some rescued dogs and cats wait much longer than others for a home, and every extra month costs their rescuers food
and vet care. This project:

1. **Predicts which pets are likely to wait longest**, using PetFinder.my's historical adoption data (a classical
   model, small enough to run inside the web app itself).
2. **Gives those pets a sponsor page** with a monthly care cost, so donors can fund the animals who need it
   most. Payments are simulated (sandbox) for the competition.
3. **Helps people find a pet to sponsor.** Sponsors choose dogs, cats, other pets or anyone, and read a line of each
   story. No machine learning here: the data has no record of who sponsors whom, so there's nothing honest to learn from
   yet. The emptiest jars come first (by share of the goal), then whoever has been waiting longest, because people tend
   to pick whoever is listed first.

A question I was curious about along the way: do happy or sad pet descriptions do better? In this data, neither: calm,
even-toned descriptions went with the fewest long waits. The data measures how fast pets were adopted, not donations, so
which kind of story makes people *give* is still open.

## Checking rescues

The demo's rescues are made up and no money moves, so nobody is checked. A visitor's practice pages open only by their own
link and never appear in anyone else's search. In a real version, a rescue would be approved before its pets appear in the
search or its pages can take gifts, the payment company would confirm its identity and pay it directly (Treat Jar would
never hold the money), and anyone could report a page, pausing gifts while someone looks. That makes fraud harder, not
impossible.

## How the sponsor pages should feel

Warm and hopeful. Each page is about one pet, with a good photo, a bit of personality, and a small, clear way to help.
Progress is easy to see, and when a pet goes home, their page says so.

## Status

- [x] Project folder, Python environment, `.gitignore`
- [x] GitHub repository
- [x] Data downloaded (kept out of this repo: the competition rules don't allow redistributing it)
- [x] Exploration: [which pets wait longest?](notebooks/01-who-waits-longest.ipynb)
- [x] [Do happy or sad descriptions work better?](notebooks/02-happy-or-sad.ipynb)
- [x] [A baseline, then the first model](notebooks/03-first-model.ipynb)
- [x] [Tuning, error analysis and choosing the model for the app](notebooks/04-choosing-the-model.ipynb)
- [x] [Black cats, long coats and names: other patterns in the data](notebooks/05-other-patterns.ipynb)
- [x] [Sponsor page mockup](mockups/sponsor-page.html) (a made-up pet; open the file in a browser)
- [x] [Rescue page mockup](mockups/rescue-pets.html): the pet list, its suggestions and their reasons
- [x] [Page editor mockup](mockups/page-editor.html): photo, story and monthly goal, with a live preview
- [x] [Web app](app/TreatJar): the pet list with the model's suggestions, adding a pet, a page editor with a live preview, a care cost calculator, and public sponsor pages with a pretend checkout
  - Nine sample pages, from three made-up rescues, keep the same addresses and start their jars over each day, such as `/Meet/biscuit`, `/Meet/maple` and `/Meet/poppy`
  - Ready for hosting: https only, limits on uploads and repeated requests, and practice rescues cleared after a day. Pets and pages are kept in memory, so run one instance
- [x] Hosting: [treatjar.moon-data.com](https://treatjar.moon-data.com) (Azure App Service)
- [x] QR codes: a card to print for each pet, made in the app with [QRCoder](https://github.com/codebude/QRCoder) (MIT), so nothing is sent to another company
- [x] Finding a pet to sponsor (`/Find`), by kind of pet, emptiest jars first
- [x] [Cost estimate per 1,000 users](docs/cost-per-1000-users.md): about $13 a month to host, nothing extra to run the model
- [x] A short feedback form (`/Feedback`) that never asks who anyone is. The answers are the one thing kept on disk; the owner reads them at `/Answers`, which exists only when a `FeedbackKey` of 12 or more characters is set on the server
- [ ] Kaggle notebook, writeup and demo video

## Running it

```powershell
python -m venv .venv
.venv\Scripts\python.exe -m pip install -r requirements.txt
```

The competition data is not included. Join the competition on Kaggle, accept its rules, then download the data into
`data/` and unzip it there.

### The web app

ASP.NET Core on .NET 10. It needs no Python and no competition data: the model is a small table of 87 numbers.

```powershell
dotnet run --project app/TreatJar                   # then open http://localhost:5350
dotnet run --project app/TreatJar -- check-model    # compares the C# scores with the Python model's
```

`model/export_points.py` retrains the model from the competition data and writes that table, along with made-up pets for
the check.

The cost calculator uses only the rescue's own prices ("a $45 bag lasts three weeks"). National averages for dogs and cats are shown
for comparison, with their sources, and are never added in.

## Credits

The model was trained on PetFinder.my's adoption data, from its
[Adoption Prediction](https://www.kaggle.com/competitions/petfinder-adoption-prediction) competition on Kaggle. The app's
points table and its short breed list come from that data. Treat Jar is a contest entry, not an official PetFinder.my service.

## Rules this project follows

- No scraping or automated requests to the live PetFinder.my website; only the historical datasets on Kaggle.
- No competition data, API keys or passwords in this repository.

## License

MIT for the code (see `LICENSE`), as the competition asks of winning entries.
