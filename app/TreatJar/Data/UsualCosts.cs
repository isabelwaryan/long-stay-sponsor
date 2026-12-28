namespace TreatJar.Data;

/// <summary>
/// What US owners spend on average, shown beside the calculator as a comparison and never counted in a pet's total.
/// Yearly figures as published, checked 12/28/2026:
///   APPA 2024-2025 National Pet Owners Survey, as listed by the Insurance Information Institute.
///     Dog: food 293, treats 60, total veterinary 331, medications 97. Cat: food 194, treats 42, veterinary 179, medications 47.
///   ASPCA "Cutting Pet Care Costs", 2021 update. Cat: litter 150.
/// Neither covers rabbits, birds or other pets, so those get no comparison.
/// </summary>
public sealed record UsualCosts(string Food, string Vet, string? Other, (string Name, string Url, bool Last)[] Sources)
{
    private const string Survey = "the American Pet Products Association’s 2024–2025 owner survey";
    private const string SurveyUrl = "https://www.iii.org/fact-statistic/facts-statistics-pet-ownership-and-insurance";
    private const string Aspca = "the ASPCA (litter, 2021)";
    private const string AspcaUrl = "https://www.aspca.org/pet-care/general-pet-care/cutting-pet-care-costs";

    private static readonly UsualCosts Dog = new(
        $"US dog owners average about {Monthly(293 + 60)} a month. Bigger dogs often need more.",
        $"US dog owners average about {Monthly(331 + 97)} a month. Every pet’s needs are different.",
        null, [(Survey, SurveyUrl, true)]);

    private static readonly UsualCosts Cat = new(
        $"US cat owners average about {Monthly(194 + 42)} a month.",
        $"US cat owners average about {Monthly(179 + 47)} a month. Every pet’s needs are different.",
        $"Litter averages about {Monthly(150)} a month.", [(Survey, SurveyUrl, false), (Aspca, AspcaUrl, true)]);

    public static UsualCosts? For(Kind kind) => kind switch { Kind.Dog => Dog, Kind.Cat => Cat, _ => null };

    private static string Monthly(decimal yearly) => "$" + Math.Round(yearly / 12, MidpointRounding.AwayFromZero).ToString("0");
}
