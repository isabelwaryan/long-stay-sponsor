using System.Numerics;

namespace TreatJar.Data;

public sealed record Match(Pet Pet, SponsorPage Page, string Address, Traits Shared);

/// <summary>
/// Finds pets for someone to sponsor. There's no record anywhere of which pets people chose to sponsor, so nothing here
/// is learned from data: it counts the words a pet and a sponsor share, which also means it can always say why.
/// </summary>
public static class Matcher
{
    /// <summary>Most words in common first. Between equals, jars with room come first, then whoever has been here longest.</summary>
    public static List<Match> Find(IEnumerable<(Pet Pet, string Address)> pets, Func<Pet, bool> kind, Traits wanted) =>
    [
        .. pets.Where(p => p.Pet is { Place: Place.HasPage, Page: not null } && kind(p.Pet))
            .Select(p => new Match(p.Pet, p.Pet.Page!, p.Address, p.Pet.Page!.Traits & wanted))
            .OrderByDescending(m => BitOperations.PopCount((uint)m.Shared))
            .ThenBy(m => m.Pet.Given >= m.Page.Goal)
            .ThenBy(m => m.Pet.Arrived)
            .ThenBy(m => m.Pet.Name, StringComparer.Ordinal)
    ];
}
