using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>
/// The public sponsor page, opened by its link. Visitors who only follow a link aren't given a practice rescue.
/// Giving is pretend: no payment details are ever asked for.
/// </summary>
public sealed class MeetModel(DemoRescues rescues, SamplePages samples) : PageModel
{
    public Pet? Pet { get; private set; }
    public SponsorPage Written { get; private set; } = null!;
    public string RescueName { get; private set; } = "";
    public bool IsMine { get; private set; }
    public bool IsSample { get; private set; }
    public bool IsHome => Pet!.Place == Place.WentHome;

    [TempData] public string? Said { get; set; }
    [TempData] public bool Sparkle { get; set; }

    /// <summary>What's in the jar: something this kind of pet would love.</summary>
    public string JarFill => Pet!.Kind switch { Kind.Dog => "dog", Kind.Cat => "cat", Kind.Rabbit => "rabbit", _ => "any" };

    public string Thanks => Pet!.Kind switch
    {
        Kind.Dog => $"Thank you! {Pet.Name} is wagging about it.",
        Kind.Cat => $"Thank you! {Pet.Name} is purring about it.",
        _ => $"Thank you from {Pet.Name}!"
    };

    private bool Found(string id)
    {
        if (samples.Find(id) is { Page: { } page } sample)
        {
            (Pet, Written, RescueName, IsSample) = (sample, page, SamplePages.RescueName, true);
            return true;
        }
        if (!Guid.TryParse(id, out var petId) || rescues.Shared(petId) is not { } shared) return false;
        (Pet, Written) = (shared.Pet, shared.Page);
        RescueName = shared.Rescue.Name;
        IsMine = rescues.Existing(HttpContext) == shared.Rescue;
        return true;
    }

    public IActionResult OnGet(string id)
    {
        if (!Found(id)) Response.StatusCode = StatusCodes.Status404NotFound;
        return Page();      // with no pet, it kindly says the page isn't here any more
    }

    public IActionResult OnPostGive(string id, int amount, string? often)
    {
        if (!Found(id)) return NotFound();
        if (IsHome) return StatusCode(StatusCodes.Status409Conflict);
        // Only the amounts on the page, as they are now
        if (!Written.Gifts().Any(g => g.Dollars == amount) || often is not ("once" or "monthly")) return BadRequest();
        var given = Pet!.Receive(amount);

        if (Request.Headers.Accept.ToString().Contains("application/json")) return new JsonResult(new { given, goal = Written.Goal });
        Said = Thanks;      // without JavaScript
        Sparkle = true;
        return RedirectToPage(new { id });
    }
}
