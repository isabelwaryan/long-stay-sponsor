namespace TreatJar.Data;

/// <summary>
/// Three finished pages at addresses that never change: /Meet/biscuit, /Meet/maple and /Meet/poppy. Everyone shares
/// them and nobody can edit them. They're made again each day, which puts the jars back to where they started.
/// </summary>
public sealed class SamplePages(TimeProvider clock)
{
    public const string RescueName = "Sunny Lane Pet Rescue";
    public static readonly string[] Names = ["Biscuit", "Maple", "Poppy"];

    private readonly Lock _lock = new();
    private DateOnly _day;
    private Dictionary<string, Pet> _pets = [];

    public Pet? Find(string address)
    {
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        lock (_lock)
        {
            if (_day != today) (_day, _pets) = (today, DemoPets.Samples(today).ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase));
            return _pets.GetValueOrDefault(address);
        }
    }
}
