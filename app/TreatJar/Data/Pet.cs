using TreatJar.Model;

namespace TreatJar.Data;

public enum Kind { Dog, Cat, Rabbit, Bird, Other }
public enum Gender { Male = 1, Female = 2, Group = 3 }
public enum GrownSize { Small = 1, Medium = 2, Large = 3, ExtraLarge = 4 }
public enum Fur { Short = 1, Medium = 2, Long = 3 }
public enum YesNo { Yes = 1, No = 2, NotSure = 3 }
public enum Health { Healthy = 1, MinorCare = 2, MajorCare = 3 }
public enum Place { WithRescue, HasPage, WentHome }

/// <summary>A pet in a rescue's care. The numbers behind the enums are the training data's own codes.</summary>
public sealed class Pet
{
    public Guid Id { get; } = Guid.NewGuid();
    public required string Name { get; init; }
    public string Rescue { get; init; } = SamplePages.RescueName;
    public Kind Kind { get; init; }
    public int AgeMonths { get; init; }
    public int BreedId { get; init; }
    public string? KindOrBreed { get; init; }
    public Gender Gender { get; init; } = Gender.Female;
    public int HowMany { get; init; } = 1;
    public GrownSize Size { get; init; } = GrownSize.Medium;
    public Fur Fur { get; init; } = Fur.Short;
    public YesNo Vaccinated { get; init; } = YesNo.Yes;
    public YesNo Dewormed { get; init; } = YesNo.Yes;
    public YesNo Sterilized { get; init; } = YesNo.Yes;
    public Health Health { get; init; } = Health.Healthy;
    public bool HasFee { get; init; }
    public int Photos { get; set; }
    public string Story { get; set; } = "";
    public DateOnly Arrived { get; init; }
    public string Look { get; init; } = "";

    public Place Place { get; set; }
    public CareCosts? Costs { get; set; }
    public Photo? Photo { get; set; }

    /// <summary>What's being written, kept while the rescuer visits the calculator. Nobody else sees it.</summary>
    public SponsorPage? Draft { get; set; }

    /// <summary>What sponsors see, once the page is up.</summary>
    public SponsorPage? Page { get; set; }
    public int Given { get => _given; init => _given = value; }
    private int _given;

    /// <summary>Adds a pretend gift to the jar. Two people can give at the same moment.</summary>
    public int Receive(int dollars) => _given > 1_000_000 ? _given : Interlocked.Add(ref _given, dollars);

    /// <summary>A drawing to show large when there's no photo, for the made-up pets that have one.</summary>
    public string? Drawing { get; init; }
    public DateOnly? NotNowUntil { get; set; }

    public int DaysHere(DateOnly today) => Math.Max(0, today.DayNumber - Arrived.DayNumber);

    // The training data's fees are in Malaysian ringgit, so the app only says whether there is one:
    // the model has just two ranges, under 50 and 50 or more.
    public PetInputs ToInputs() => new(
        AgeMonths, HowMany, HasFee ? 50 : 0, Photos, Story.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length,
        Kind == Kind.Dog ? 1 : 2, BreedId, (int)Gender, (int)Size, (int)Fur,
        (int)Vaccinated, (int)Dewormed, (int)Sterilized, (int)Health);
}

public sealed record Breed(int Id, Kind Kind, string Name);

/// <summary>The breeds with their own row in the model's table. Any other breed shares one row (id 0).</summary>
public static class Breeds
{
    public const int MixedDog = 307, ShortHairCat = 266;

    public static readonly Breed[] All =
    [
        new(307, Kind.Dog, "Mixed breed"), new(20, Kind.Dog, "Beagle"), new(60, Kind.Dog, "Chihuahua"), new(69, Kind.Dog, "Cocker spaniel"),
        new(76, Kind.Dog, "Dalmatian"), new(78, Kind.Dog, "Doberman pinscher"), new(103, Kind.Dog, "German shepherd"),
        new(109, Kind.Dog, "Golden retriever"), new(119, Kind.Dog, "Husky"), new(128, Kind.Dog, "Jack Russell terrier"),
        new(141, Kind.Dog, "Labrador retriever"), new(152, Kind.Dog, "Miniature pinscher"), new(179, Kind.Dog, "Poodle"),
        new(189, Kind.Dog, "Rottweiler"), new(195, Kind.Dog, "Schnauzer"), new(205, Kind.Dog, "Shih Tzu"), new(213, Kind.Dog, "Spitz"),
        new(218, Kind.Dog, "Terrier"),
        new(266, Kind.Cat, "Domestic short hair"), new(265, Kind.Cat, "Domestic medium hair"), new(264, Kind.Cat, "Domestic long hair"),
        new(243, Kind.Cat, "American shorthair"), new(247, Kind.Cat, "Bengal"), new(251, Kind.Cat, "British shorthair"),
        new(254, Kind.Cat, "Calico"), new(276, Kind.Cat, "Maine coon"), new(283, Kind.Cat, "Oriental shorthair"), new(285, Kind.Cat, "Persian"),
        new(292, Kind.Cat, "Siamese"), new(299, Kind.Cat, "Tabby"), new(303, Kind.Cat, "Tortoiseshell"), new(306, Kind.Cat, "Tuxedo")
    ];

    public static Breed? Find(int id, Kind kind) => All.FirstOrDefault(b => b.Id == id && b.Kind == kind);
}
