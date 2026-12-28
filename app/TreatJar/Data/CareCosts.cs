using System.ComponentModel.DataAnnotations;

namespace TreatJar.Data;

/// <summary>
/// Turns the prices a rescuer knows ("a $45 bag lasts three weeks") into a month of care for one pet.
/// It uses only the rescuer's own numbers: the app never guesses what care costs.
/// </summary>
public sealed class CareCosts
{
    private const string Money = "From $0 to $10,000.";
    public const decimal DaysInMonth = 365m / 12;

    [Range(0, 10000, ErrorMessage = Money)] public decimal? FoodPrice { get; set; }
    [Range(0.1, 1000, ErrorMessage = "From 0.1 to 1,000.")] public decimal? FoodLasts { get; set; }
    public Unit FoodUnit { get; set; } = Unit.Weeks;

    [Range(0, 10000, ErrorMessage = Money)] public decimal? LitterPrice { get; set; }
    [Range(0.1, 1000, ErrorMessage = "From 0.1 to 1,000.")] public decimal? LitterLasts { get; set; }
    public Unit LitterUnit { get; set; } = Unit.Weeks;

    [Range(0, 10000, ErrorMessage = Money)] public decimal? PreventionPrice { get; set; }
    [Range(0.1, 1000, ErrorMessage = "From 0.1 to 1,000.")] public decimal? PreventionLasts { get; set; }
    public Unit PreventionUnit { get; set; } = Unit.Months;

    [Range(0, 10000, ErrorMessage = Money)] public decimal? YearlyVet { get; set; }
    [Range(0, 10000, ErrorMessage = Money)] public decimal? MonthlyMedicine { get; set; }

    [Range(0, 10000, ErrorMessage = Money)] public decimal? Treatment { get; set; }
    [Range(1, 24, ErrorMessage = "From 1 to 24 months.")] public int? TreatmentMonths { get; set; } = 3;

    [Range(0, 1000000, ErrorMessage = "From $0 to $1,000,000.")] public decimal? SharedBills { get; set; }
    [Range(1, 10000, ErrorMessage = "At least 1.")] public int? SharedPets { get; set; }

    public enum Unit { Days, Weeks, Months }

    // Each part is rounded up to a whole dollar, so the month is covered and the parts add up to the goal
    public int Food => RoundUp(PerMonth(FoodPrice, FoodLasts, FoodUnit));
    public int Vet => RoundUp((YearlyVet ?? 0) / 12 + (MonthlyMedicine ?? 0) + PerMonth(PreventionPrice, PreventionLasts, PreventionUnit)
        + Divide(Treatment, TreatmentMonths));
    public int Other => RoundUp(PerMonth(LitterPrice, LitterLasts, LitterUnit) + Divide(SharedBills, SharedPets));

    public int Goal => Food + Vet + Other;

    /// <summary>A price was typed without the number it needs to be divided by, so it isn't counted yet.</summary>
    public IEnumerable<string> Waiting()
    {
        if (FoodPrice > 0 && FoodLasts is null) yield return "how long the food lasts";
        if (LitterPrice > 0 && LitterLasts is null) yield return "how long the litter or bedding lasts";
        if (PreventionPrice > 0 && PreventionLasts is null) yield return "how long the flea and worm medicine lasts";
        if (Treatment > 0 && TreatmentMonths is null) yield return "how many months to spread the treatment over";
        if (SharedBills > 0 && SharedPets is null) yield return "how many pets share the bills";
    }

    public CareCosts Copy() => (CareCosts)MemberwiseClone();

    private static int RoundUp(decimal amount) => (int)Math.Ceiling(Math.Round(amount, 2));

    private static decimal Divide(decimal? cost, int? by) => cost is > 0 && by is > 0 ? cost.Value / by.Value : 0;

    private static decimal PerMonth(decimal? price, decimal? lasts, Unit unit)
    {
        if (price is not > 0 || lasts is not > 0) return 0;
        return unit switch
        {
            Unit.Days => price.Value / lasts.Value * DaysInMonth,
            Unit.Weeks => price.Value / (lasts.Value * 7) * DaysInMonth,
            _ => price.Value / lasts.Value
        };
    }
}
