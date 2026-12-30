using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

public sealed class CostsModel(Rescue rescue) : PageModel
{
    public Pet Pet { get; private set; } = null!;
    public UsualCosts? Usual => UsualCosts.For(Pet.Kind);
    [BindProperty] public CareCosts Costs { get; set; } = new();
    [TempData] public string? Said { get; set; }

    public static string Dollars(decimal amount) => "$" + amount.ToString("N0", CultureInfo.InvariantCulture);

    private bool Found(Guid id)
    {
        Pet = rescue.Find(id)!;
        if (Pet is null) Said = Rescue.Gone;
        return Pet is not null;
    }

    public IActionResult OnGet(Guid id)
    {
        if (!Found(id)) return RedirectToPage("/Index");
        Costs = Pet.Costs?.Copy() ?? new();
        return Page();
    }

    /// <summary>The sum on its own, for the page to refresh while the rescuer types. Boxes with a mistake count as empty.</summary>
    public IActionResult OnPostSum(Guid id)
    {
        if (!Found(id)) return NotFound();
        foreach (var (key, entry) in ModelState)
            if (entry.Errors.Count > 0 && key.StartsWith("Costs.") && typeof(CareCosts).GetProperty(key[6..]) is { CanWrite: true } box && Nullable.GetUnderlyingType(box.PropertyType) is not null)
                box.SetValue(Costs, null);
        return Partial("_CostSum", this);
    }

    public IActionResult OnPost(Guid id)
    {
        if (!Found(id)) return RedirectToPage("/Index");
        if (!ModelState.IsValid) return Page();
        Pet.Costs = Costs;
        // Into the page being written, along with whatever has been typed there so far
        var written = Pet.Draft ?? Pet.Page ?? new(Pet.Story, 0, 0, 0);
        Pet.Draft = written with { Food = Costs.Food, Vet = Costs.Vet, Other = Costs.Other };
        Said = $"{Pet.Name}’s month of care is {Dollars(Costs.Goal)}.";
        return RedirectToPage("/Edit", new { id });
    }
}
