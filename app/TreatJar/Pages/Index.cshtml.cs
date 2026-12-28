using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;
using TreatJar.Model;

namespace TreatJar.Pages;

public sealed record PetRow(Pet Pet, Suggestion? Suggestion, int DaysHere);

public sealed class IndexModel(Rescue rescue, Suggester suggester) : PageModel
{
    public static readonly (string Key, string Label)[] Groups = [("all", "All"), ("dog", "Dogs"), ("cat", "Cats"), ("other", "Other pets")];

    public Rescue Rescue => rescue;
    public string Show { get; private set; } = "all";
    public List<PetRow> Suggested { get; private set; } = [];
    public List<PetRow> WithPage { get; private set; } = [];
    public List<PetRow> Rest { get; private set; } = [];
    public List<PetRow> Home { get; private set; } = [];

    [TempData] public string? Said { get; set; }
    [TempData] public bool Sparkle { get; set; }

    public static bool InGroup(Pet pet, string group) => group switch
    {
        "dog" => pet.Kind == Kind.Dog,
        "cat" => pet.Kind == Kind.Cat,
        "other" => pet.Kind is not (Kind.Dog or Kind.Cat),
        _ => true
    };

    public void OnGet(string? show)
    {
        if (Groups.Any(g => g.Key == show)) Show = show!;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var rows = rescue.Pets.Select(p => new PetRow(p, suggester.For(p, today), p.DaysHere(today))).ToList();
        Suggested = [.. rows.Where(r => r.Suggestion is not null).OrderByDescending(r => r.DaysHere)];
        WithPage = [.. rows.Where(r => r.Pet.Place == Place.HasPage)];
        Rest = [.. rows.Where(r => r.Suggestion is null && r.Pet.Place == Place.WithRescue)];
        Home = [.. rows.Where(r => r.Pet.Place == Place.WentHome)];
    }

    public IActionResult OnPostNotNow(Guid id)
    {
        if (rescue.Find(id) is { } pet)
        {
            pet.NotNowUntil = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(1);
            Said = $"No problem. We’ll suggest {pet.Name} again in a month.";
        }
        return RedirectToPage();
    }

    public IActionResult OnPostWentHome(Guid id)
    {
        if (rescue.Find(id) is { } pet)
        {
            pet.Place = Place.WentHome;
            Said = pet.Page is null ? $"{pet.Name} went home!" : $"{pet.Name} went home! Their page now shares the good news with sponsors.";
            Sparkle = true;
        }
        return RedirectToPage();
    }

    public IActionResult OnPostStartOver()
    {
        rescue.StartOver();
        return RedirectToPage();
    }
}
