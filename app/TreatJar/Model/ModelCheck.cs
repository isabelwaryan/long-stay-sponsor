using System.Text.Json;

namespace TreatJar.Model;

/// <summary>Scores the made-up pets in check-pets.json and compares each answer with the Python model's.</summary>
public static class ModelCheck
{
    private sealed record Example(PetInputs Pet, double Risk);

    public static int Run(PetScorer model, string path)
    {
        var examples = JsonSerializer.Deserialize<Example[]>(File.ReadAllText(path), JsonSerializerOptions.Web)!;
        var largest = examples.Max(e => Math.Abs(model.Risk(e.Pet) - e.Risk));
        var passed = examples.Length > 0 && largest < 1e-9;
        Console.WriteLine($"{examples.Length} made-up pets; largest difference from the Python model: {largest:0.0e+0}. {(passed ? "They match." : "THEY DON'T MATCH.")}");
        return passed ? 0 : 1;
    }
}
