using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>
/// For sponsors: two quick questions, then a few pets that fit. Searches the sample pages, plus the visitor's own pages
/// if they have a practice rescue. Another visitor's pages are never shown: those open only by their link.
/// </summary>
public sealed class FindModel(DemoRescues rescues, SamplePages samples) : PageModel
{
    public static readonly (string Key, string Label)[] Kinds = [("all", "Anyone"), ("dog", "Dogs"), ("cat", "Cats"), ("other", "Rabbits, birds and more")];

    public bool Asked { get; private set; }
    public string Kind { get; private set; } = "all";
    public Traits Wanted { get; private set; }
    public List<Match> Best { get; private set; } = [];
    public List<Match> More { get; private set; } = [];

    public void OnGet(string? kind, [FromQuery(Name = "like")] Traits[]? like)
    {
        Asked = kind is not null;
        if (Kinds.Any(k => k.Key == kind)) Kind = kind!;
        Wanted = TraitWords.Together(like);
        if (!Asked) return;

        var mine = rescues.Existing(HttpContext)?.Pets ?? [];
        var pets = mine.Select(p => (p, p.Id.ToString()))      // the matcher keeps only those with a page up
            // The practice rescue has its own Biscuit and Maple. Theirs count, even when they've gone home or have no page
            .Concat(samples.All().Where(s => !mine.Any(p => p.Name == s.Name && p.Kind == s.Kind)).Select(s => (s, s.Name.ToLowerInvariant())));
        var found = Matcher.Find(pets, p => IndexModel.InGroup(p, Kind), Wanted);
        Best = [.. found.Where(m => Wanted == Traits.None || m.Shared != Traits.None).Take(3)];
        More = [.. found.Except(Best)];
    }

    /// <summary>"Just like you asked: playful, cuddly."</summary>
    public static string Why(Match match) => $"Just like you asked: {string.Join(", ", TraitWords.Labels(match.Shared)).ToLowerInvariant()}.";
}
