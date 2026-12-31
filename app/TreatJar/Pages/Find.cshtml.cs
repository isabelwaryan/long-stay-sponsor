using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

public sealed record PetToMeet(Pet Pet, SponsorPage Page, string Address);

/// <summary>
/// For sponsors: every pet with a page, by kind. Shows the sample pages, plus the visitor's own pages if they have a
/// practice rescue. Another visitor's pages are never shown: those open only by their link.
/// </summary>
public sealed class FindModel(DemoRescues rescues, SamplePages samples) : PageModel
{
    public string Kind { get; private set; } = "all";
    public List<PetToMeet> Pets { get; private set; } = [];

    public void OnGet(string? kind)
    {
        if (PetsModel.Groups.Any(g => g.Key == kind)) Kind = kind!;
        var mine = rescues.Existing(HttpContext)?.Pets ?? [];
        var all = mine.Select(p => (Pet: p, Address: p.Id.ToString()))
            // The practice rescue has its own Biscuit and Maple. Theirs count, even when they've gone home or have no page
            .Concat(samples.All().Where(s => !mine.Any(p => p.Name == s.Name && p.Kind == s.Kind)).Select(s => (Pet: s, Address: s.Name.ToLowerInvariant())));

        // People tend to pick whoever is listed first, so the emptiest jars go first, then whoever has been here longest.
        // It goes by the share of the goal, so small pets with small goals get a fair turn.
        Pets =
        [
            .. all.Where(p => p.Pet is { Place: Place.HasPage, Page: not null })
                .Select(p => new PetToMeet(p.Pet, p.Pet.Page!, p.Address))
                .OrderBy(p => Math.Min(1m, (decimal)p.Pet.Given / Math.Max(1, p.Page.Goal)))
                .ThenBy(p => p.Pet.Arrived)
                .ThenBy(p => p.Pet.Name, StringComparer.Ordinal)
        ];
    }

    public IEnumerable<PetToMeet> Shown => Pets.Where(p => PetsModel.InGroup(p.Pet, Kind));
}
