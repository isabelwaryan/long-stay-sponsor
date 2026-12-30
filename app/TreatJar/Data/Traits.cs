namespace TreatJar.Data;

/// <summary>A few words for a pet's character. A rescue ticks the ones that fit, and sponsors look for them.</summary>
[Flags]
public enum Traits { None = 0, Playful = 1, Cuddly = 2, Calm = 4, Talkative = 8, Shy = 16, Snacks = 32 }

public static class TraitWords
{
    public static readonly (Traits Trait, string Label)[] All =
    [
        (Traits.Playful, "Playful"), (Traits.Cuddly, "Cuddly"), (Traits.Calm, "Calm"),
        (Traits.Talkative, "Talkative"), (Traits.Shy, "Shy at first"), (Traits.Snacks, "Loves snacks")
    ];

    /// <summary>Puts ticked boxes together, leaving out any number that isn't one of ours.</summary>
    public static Traits Together(IEnumerable<Traits>? ticked)
    {
        var both = (ticked ?? []).Aggregate(Traits.None, (sum, t) => sum | t);
        return All.Aggregate(Traits.None, (kept, t) => kept | (both & t.Trait));
    }

    public static IEnumerable<string> Labels(Traits traits) => All.Where(t => traits.HasFlag(t.Trait)).Select(t => t.Label);
}
