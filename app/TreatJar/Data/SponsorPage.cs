namespace TreatJar.Data;

/// <summary>What a rescue writes for a pet's sponsor page. The monthly goal is the three amounts added up.</summary>
public sealed record SponsorPage(string Story, int Food, int Vet, int Other, Traits Traits = Traits.None)
{
    public int Goal => Food + Vet + Other;

    /// <summary>Three amounts to give, with what each one covers.</summary>
    public (int Dollars, string Covers)[] Gifts()
    {
        var week = (int)Math.Round(Food / 4m, MidpointRounding.AwayFromZero);
        return week > 5
            ? [(5, "a bag of treats"), (week, "a week of food"), (week * 2, "two weeks of food")]
            : [(5, "a little help"), (10, "a bit more"), (20, "a big boost")];
    }
}
