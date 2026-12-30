namespace TreatJar.Data;

/// <summary>
/// Finished pages at addresses that never change, such as /Meet/biscuit, /Meet/maple and /Meet/poppy. Everyone shares
/// them and nobody can edit them. They're made again each day, which puts the jars back to where they started.
/// </summary>
public sealed class SamplePages(TimeProvider clock)
{
    /// <summary>Three made-up rescues, so a search shows pets from more than one. Every practice rescue is the first.</summary>
    public const string RescueName = "Sunny Lane Pet Rescue", CatRescue = "Slow Blink Cat Rescue", SmallRescue = "Hop and Feather Rescue";
    /// <summary>The three linked by name. The others turn up under "Find a pet to sponsor".</summary>
    public static readonly string[] Names = ["Biscuit", "Maple", "Poppy"];

    private readonly Lock _lock = new();
    private DateOnly _day;
    private Dictionary<string, Pet> _pets = [];

    public Pet? Find(string address) => Today().GetValueOrDefault(address);
    public IReadOnlyCollection<Pet> All() => Today().Values;

    private Dictionary<string, Pet> Today()
    {
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        lock (_lock)
        {
            if (_day != today) (_day, _pets) = (today, DemoPets.Samples(today).ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase));
            return _pets;
        }
    }
}
