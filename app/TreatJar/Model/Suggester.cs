using TreatJar.Data;

namespace TreatJar.Model;

/// <summary>Why a pet is suggested for a sponsor page, in words a rescuer would use, and sometimes a tip.</summary>
public sealed record Suggestion(string Why, string? Tip = null);

/// <summary>
/// Chooses which pets to suggest. A real wait of two months beats any prediction; after that, the model picks the top
/// fifth of each group. Reasons are kind, are never causes, and never mention sterilization or a score.
/// </summary>
public sealed class Suggester(PetScorer model)
{
    public const int LongWaitDays = 60;

    public Suggestion? For(Pet pet, DateOnly today)
    {
        if (pet.Place != Place.WithRescue || pet.NotNowUntil > today) return null;

        if (pet.DaysHere(today) >= LongWaitDays)
            return new($"With you for {Words.Span(pet.DaysHere(today))}", pet.Photos == 0 ? PhotoTip : null);

        // The model only learned from dogs and cats
        if (pet.Kind is not (Kind.Dog or Kind.Cat))
            return pet.Photos == 0 ? new($"{pet.Name}’s adoption listing is ready for a first photo", PhotoTip) : null;

        var inputs = pet.ToInputs();
        var group = (pet.Kind == Kind.Dog ? "dog" : "cat") + (pet.AgeMonths < 6 ? "-young" : "-grown");
        return model.Risk(inputs) >= model.SuggestAbove(group) ? Explain(pet, inputs) : null;
    }

    private const string PhotoTip = "People love to see who they’re helping.";

    private Suggestion Explain(Pet pet, PetInputs inputs)
    {
        if (pet.Photos == 0) return new($"{pet.Name}’s adoption listing is ready for a first photo", PhotoTip);

        // Kind and breed overlap in the model, so they count as one reason
        var breed = model.MoreThanUsual("Type", inputs.Type) + model.MoreThanUsual("Breed1", inputs.Breed1);
        var age = model.MoreThanUsual("Age", inputs.Age);
        var fewPhotos = pet.Photos <= 2 && model.MoreThanUsual("PhotoAmt", inputs.PhotoAmt) > 0;
        var shortStory = inputs.Words < 17 && model.MoreThanUsual("words", inputs.Words) > 0;

        var who = Words.Describe(pet);
        var why = (fewPhotos, shortStory) switch
        {
            (true, _) => $"{pet.Name}’s adoption listing has {(pet.Photos == 1 ? "one photo" : "two photos")} so far",
            (_, true) => $"{pet.Name}’s adoption listing has room for more of the story",
            _ when age > 0 || breed > 0 => who,
            _ => "A page could help people get to know " + pet.Name
        };
        var tip = fewPhotos ? $"A few more photos there would help people get to know {pet.Name}."
            : shortStory ? $"What does {pet.Name} love? A sentence or two is plenty."
            : null;
        return new(why, tip);
    }
}
