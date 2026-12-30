using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>A sponsor page as people will see it, from the live page or from what's being typed.</summary>
public sealed record SponsorCard(Pet Pet, SponsorPage Page);

[RequestSizeLimit(2_000_000)]
public sealed class EditModel(Rescue rescue, DemoRescues rescues) : PageModel
{
    public sealed class Form
    {
        private const string Amount = "From $0 to $10,000.";
        [StringLength(3000, ErrorMessage = "So much to love! Up to 3,000 characters, please.")] public string? Story { get; set; }
        [Range(0, 10000, ErrorMessage = Amount)] public decimal? Food { get; set; }
        [Range(0, 10000, ErrorMessage = Amount)] public decimal? Vet { get; set; }
        [Range(0, 10000, ErrorMessage = Amount)] public decimal? Other { get; set; }

        public Traits[]? Traits { get; set; }

        public SponsorPage ToPage() => new(Story?.Trim() ?? "", Money(Food), Money(Vet), Money(Other), TraitWords.Together(Traits));
        private static int Money(decimal? amount) => (int)Math.Ceiling(Math.Clamp(amount ?? 0, 0, 10000));
    }

    public Pet Pet { get; private set; } = null!;
    [BindProperty] public Form Input { get; set; } = new();
    [BindProperty] public IFormFile? Upload { get; set; }
    [TempData] public string? Said { get; set; }
    [TempData] public bool Sparkle { get; set; }

    public SponsorCard Card => new(Pet, Input.ToPage());

    public (string Ask, string Start)[] Starters =>
    [
        (Pet.Kind switch
        {
            Kind.Dog => $"What makes {Pet.Name}’s tail wag?",
            Kind.Cat => $"What makes {Pet.Name} purr?",
            Kind.Rabbit => $"What makes {Pet.Name} hop for joy?",
            Kind.Bird => $"What makes {Pet.Name} sing?",
            _ => $"What makes {Pet.Name} happy?"
        }, $"{Pet.Name} lights up when "),
        ($"What’s {Pet.Name}’s personality like?", $"{Pet.Name} is the kind of pet who "),
        ("What does a perfect day look like?", $"A perfect day for {Pet.Name} starts with "),
        ("What’s a funny little habit?", $"Ask anyone here about {Pet.Name} and they’ll tell you ")
    ];

    private bool Found(Guid id)
    {
        Pet = rescue.Find(id)!;
        if (Pet is { Place: not Place.WentHome }) return true;
        Said = Pet is null ? Rescue.Gone : $"{Pet.Name} already went home!";
        return false;
    }

    public IActionResult OnGet(Guid id)
    {
        if (!Found(id)) return RedirectToPage("/Index");
        var page = Pet.Draft ?? Pet.Page ?? new(Pet.Story, Pet.Costs?.Food ?? 0, Pet.Costs?.Vet ?? 0, Pet.Costs?.Other ?? 0);
        Input = new() { Story = page.Story, Food = Shown(page.Food), Vet = Shown(page.Vet), Other = Shown(page.Other), Traits = [page.Traits] };
        return Page();
    }

    private static decimal? Shown(int amount) => amount == 0 ? null : amount;

    /// <summary>The preview on its own, refreshed while the rescuer types.</summary>
    public IActionResult OnPostPreview(Guid id) => Found(id) ? Partial("_SponsorCard", Card) : NotFound();

    /// <summary>Keeps what's written so far and opens the calculator.</summary>
    public async Task<IActionResult> OnPostCosts(Guid id)
    {
        if (!Found(id)) return RedirectToPage("/Index");
        await KeepPhoto();
        if (!ModelState.IsValid) return Page();
        Pet.Draft = Input.ToPage();
        return RedirectToPage("/Costs", new { id });
    }

    public async Task<IActionResult> OnPost(Guid id)
    {
        if (!Found(id)) return RedirectToPage("/Index");
        await KeepPhoto();
        var page = Input.ToPage();
        if (page.Goal == 0 && !ModelState.Any(box => box.Key is "Input.Food" or "Input.Vet" or "Input.Other" && box.Value?.Errors.Count > 0))
            ModelState.AddModelError("Input.Food", $"Add an amount to set {Pet.Name}’s goal.");
        if (page.Story == "") ModelState.AddModelError("Input.Story", $"Add a sentence about {Pet.Name} and you’re all set.");
        if (!ModelState.IsValid) return Page();

        var first = Pet.Place != Place.HasPage;
        Pet.Page = page;
        Pet.Story = page.Story;
        Pet.Draft = null;
        Pet.Place = Place.HasPage;
        Said = first ? $"{Pet.Name}’s page is up! Copy the link to share it." : $"{Pet.Name}’s page is up to date.";
        Sparkle = first;
        return RedirectToPage("/Meet", new { id });
    }

    public IActionResult OnPostTakeDown(Guid id)
    {
        if (!Found(id)) return RedirectToPage("/Index");
        if (Pet.Page is { } page)
        {
            Pet.Draft = page;      // still there if they change their mind
            Pet.Page = null;
            Pet.Place = Place.WithRescue;
            Said = $"{Pet.Name}’s page is down. We’ve kept the words and amounts in case you want it back.";
        }
        return RedirectToPage("/Index");
    }

    private async Task KeepPhoto()
    {
        if (Upload is null || Upload.Length == 0) return;
        Photo? photo = null;
        if (Upload.Length <= Photo.MostBytes)
        {
            using var copy = new MemoryStream();
            await Upload.CopyToAsync(copy);
            photo = Photo.Read(copy.ToArray());
        }
        if (photo is null) { ModelState.AddModelError("Upload", "We couldn’t use that photo. Could you try another one?"); return; }
        Pet.Photo = photo;
        Pet.Photos = Math.Max(Pet.Photos, 1);
        rescues.MakeRoomForPhotos(rescue);
    }
}
