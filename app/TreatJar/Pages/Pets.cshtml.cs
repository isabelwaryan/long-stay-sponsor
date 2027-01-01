using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;
using TreatJar.Model;

namespace TreatJar.Pages;

public sealed record PetRow(Pet Pet, Suggestion? Suggestion, int DaysHere);

public sealed class PetsModel(Rescue rescue, Suggester suggester) : PageModel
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
    [TempData] public Guid? JustHome { get; set; }

    /// <summary>The pet who just went home, if sponsors had a page to follow: shown as an example note. Nothing is ever sent.</summary>
    public Pet? ExampleNote => JustHome is { } id && rescue.Find(id) is { Place: Place.WentHome, Page: not null } pet ? pet : null;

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

    public IActionResult OnPostNotNow(Guid id, string? show)
    {
        if (rescue.Find(id) is { } pet)
        {
            pet.NotNowUntil = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(1);
            Said = $"No problem. We’ll suggest {pet.Name} again in a month.";
        }
        else Said = Data.Rescue.Gone;
        return RedirectToPage(new { show });
    }

    public IActionResult OnPostWentHome(Guid id, string? show)
    {
        if (rescue.Find(id) is { } pet)
        {
            pet.Place = Place.WentHome;
            Said = pet.Page is null ? $"{pet.Name} went home!" : $"{pet.Name} went home! Their page now says so, too.";
            Sparkle = true;
            JustHome = id;
        }
        else Said = Data.Rescue.Gone;
        return RedirectToPage(new { show });
    }

    /// <summary>For a mis-tap: puts the pet back as it was, page and jar included.</summary>
    public IActionResult OnPostUndoHome(Guid id, string? show)
    {
        if (rescue.Find(id) is not { } pet) Said = Data.Rescue.Gone;
        else if (pet.Place == Place.WentHome)
        {
            pet.Place = pet.Page is null ? Place.WithRescue : Place.HasPage;
            Said = $"{pet.Name} is back on your list.";
        }
        return RedirectToPage(new { show });
    }

    public IActionResult OnPostStartOver()
    {
        rescue.StartOver();
        return RedirectToPage();
    }
}
