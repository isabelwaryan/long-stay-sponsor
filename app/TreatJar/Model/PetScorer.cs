using System.Text.Json;

namespace TreatJar.Model;

/// <summary>What the model knows about a pet: the 14 inputs chosen in notebook 04, coded as in the training data.</summary>
public sealed record PetInputs(
    int Age, int Quantity, int Fee, int PhotoAmt, int Words,
    int Type, int Breed1, int Gender, int MaturitySize, int FurLength,
    int Vaccinated, int Dewormed, int Sterilized, int Health)
{
    public IEnumerable<(string Name, int Value)> All() =>
    [
        ("Age", Age), ("Quantity", Quantity), ("Fee", Fee), ("PhotoAmt", PhotoAmt), ("words", Words),
        ("Type", Type), ("Breed1", Breed1), ("Gender", Gender), ("MaturitySize", MaturitySize), ("FurLength", FurLength),
        ("Vaccinated", Vaccinated), ("Dewormed", Dewormed), ("Sterilized", Sterilized), ("Health", Health)
    ];
}

/// <summary>
/// The model from notebook 04: look up each input's points, add them, and turn the total into a chance of a long stay.
/// The tables are written by model/export_points.py, so there is no Python to run here.
/// </summary>
public sealed class PetScorer
{
    private sealed record Table(double Usual, double[]? Starts, double[]? Points, Dictionary<string, double>? Codes, double Rare);
    private sealed record Saved(double Start, Dictionary<string, double> SuggestAbove, Dictionary<string, Table> Inputs);

    private readonly Saved _saved;
    private PetScorer(Saved saved) => _saved = saved;

    public static PetScorer Load(string path) =>
        new(JsonSerializer.Deserialize<Saved>(File.ReadAllText(path), JsonSerializerOptions.Web)
            ?? throw new InvalidDataException($"{path} is empty."));

    /// <summary>The chance, from 0 to 1, of waiting more than 100 days. Only for choosing suggestions; never shown to anyone.</summary>
    public double Risk(PetInputs pet)
    {
        var total = _saved.Start + pet.All().Sum(input => Points(input.Name, input.Value));
        return 1 / (1 + Math.Exp(-total));
    }

    /// <summary>How many more points this value adds than the average listing's does.</summary>
    public double MoreThanUsual(string input, int value) => Points(input, value) - _saved.Inputs[input].Usual;

    /// <summary>The risk that puts a pet in the top fifth of its group, such as "cat-young".</summary>
    public double SuggestAbove(string group) => _saved.SuggestAbove[group];

    private double Points(string input, int value)
    {
        var table = _saved.Inputs[input];
        if (table.Starts is { } starts)
            return table.Points![starts.Count(start => value >= start)];   // the last range whose start it has reached
        return table.Codes!.GetValueOrDefault(value.ToString(), table.Rare);
    }
}
