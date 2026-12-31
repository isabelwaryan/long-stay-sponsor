using System.Text.Json;
using System.Text.Json.Serialization;

namespace TreatJar.Data;

public enum Trying { Looking, Rescue, Sponsor }

/// <summary>One visitor's answers. Nothing here says who they are.</summary>
public sealed record Answer(DateTime Sent, Trying As, string Confusing, string Liked);

/// <summary>
/// Keeps feedback in a small file, one answer per line. On Azure it's in HOME/data, which survives restarts and new
/// versions of the app (everything else here lives in memory). Elsewhere it's in the computer's temporary folder.
/// </summary>
public sealed class FeedbackBox
{
    private const long MostBytes = 5_000_000;
    private static readonly JsonSerializerOptions Json = new() { Converters = { new JsonStringEnumConverter() } };
    private readonly Lock _gate = new();
    private readonly string _file;

    public FeedbackBox(IConfiguration settings)
    {
        var onAzure = Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME") is not null;
        var home = Environment.GetEnvironmentVariable("HOME");
        _file = settings["FeedbackFile"]
            ?? (onAzure && home is not null ? Path.Combine(home, "data", "feedback.jsonl") : Path.Combine(Path.GetTempPath(), "TreatJar", "feedback.jsonl"));
    }

    /// <summary>False when the box is full, so a flood of junk can't fill the server's disk.</summary>
    public bool Add(Answer answer)
    {
        lock (_gate)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            if (new FileInfo(_file) is { Exists: true, Length: > MostBytes }) return false;
            File.AppendAllText(_file, JsonSerializer.Serialize(answer, Json) + "\n");
            return true;
        }
    }

    /// <summary>Newest first. A line that can't be read is skipped, so one bad line never hides the rest.</summary>
    public List<Answer> All()
    {
        string[] lines;
        lock (_gate) lines = File.Exists(_file) ? File.ReadAllLines(_file) : [];
        return [.. lines.Select(Read).OfType<Answer>().Reverse()];
    }

    private static Answer? Read(string line)
    {
        try { return JsonSerializer.Deserialize<Answer>(line, Json); }
        catch (JsonException) { return null; }
    }
}
