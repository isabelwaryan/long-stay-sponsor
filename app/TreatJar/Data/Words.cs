namespace TreatJar.Data;

/// <summary>The small phrases about a pet that several pages share.</summary>
public static class Words
{
    /// <summary>Which drawing stands in for a photo. A guinea pig has its own face, though its kind is "other".</summary>
    public static string Portrait(Pet pet) =>
        pet.Kind == Kind.Other && pet.KindOrBreed?.Contains("guinea pig", StringComparison.OrdinalIgnoreCase) == true
            ? "guineapig" : pet.Kind.ToString().ToLowerInvariant();

    public static string Count(int n, string thing) => n == 1 ? $"1 {thing}" : $"{n} {thing}s";

    public static string Span(int days) => days switch
    {
        < 14 => Count(Math.Max(days, 1), "day"),
        < 60 => Count(days / 7, "week"),
        < 730 => Count((int)(days / 30.44), "month"),
        _ => Count((int)(days / 365.25), "year")
    };

    public static string Age(int months) => months switch
    {
        0 => "under a month old",
        < 24 when months != 12 => Count(months, "month") + " old",
        _ => Count(months / 12, "year") + " old"
    };

    public static string Breed(Pet pet) => Breeds.Find(pet.BreedId, pet.Kind)?.Name
        ?? (string.IsNullOrWhiteSpace(pet.KindOrBreed) ? pet.Kind == Kind.Other ? "" : pet.Kind.ToString() : pet.KindOrBreed);

    public static string Facts(Pet pet) => string.Join(" · ", new[] { Age(pet.AgeMonths), Breed(pet) }.Where(s => s != ""));

    /// <summary>"Adult mixed-breed dog", "Young tabby cat", "Husky puppy". Dogs and cats only.</summary>
    public static string Describe(Pet pet)
    {
        var breed = pet.BreedId switch
        {
            Breeds.MixedDog => "mixed-breed",
            _ => Breeds.Find(pet.BreedId, pet.Kind)?.Name ?? ""
        };
        if (breed.StartsWith("Domestic ")) breed = "d" + breed[1..];
        var words = pet.AgeMonths < 6
            ? $"{breed} {(pet.Kind == Kind.Dog ? "puppy" : "kitten")}"
            : $"{(pet.AgeMonths < 12 ? "Young" : "Adult")} {breed} {pet.Kind.ToString().ToLowerInvariant()}";
        words = string.Join(' ', words.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return char.ToUpperInvariant(words[0]) + words[1..];
    }
}
