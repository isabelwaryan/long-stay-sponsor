using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

public sealed class AddModel(Rescue rescue) : PageModel
{
    public sealed class Form : IValidatableObject
    {
        [Required(ErrorMessage = "What’s their name?"), StringLength(40, ErrorMessage = "Up to 40 letters, please.")] public string Name { get; set; } = "";
        [EnumDataType(typeof(Kind))] public Kind Kind { get; set; }
        public int BreedId { get; set; }
        [StringLength(40, ErrorMessage = "Up to 40 letters, please.")] public string? KindOrBreed { get; set; }
        [Required(ErrorMessage = "A best guess is fine."), Range(0, 300, ErrorMessage = "Please check the age.")] public int? Age { get; set; }
        [RegularExpression("months|years")] public string AgeIn { get; set; } = "years";
        [EnumDataType(typeof(Gender))] public Gender Gender { get; set; } = Gender.Female;
        [Range(1, 20, ErrorMessage = "From 1 to 20.")] public int HowMany { get; set; } = 1;
        [DataType(DataType.Date)] public DateOnly Arrived { get; set; }
        [EnumDataType(typeof(GrownSize))] public GrownSize Size { get; set; } = GrownSize.Medium;
        [EnumDataType(typeof(Fur))] public Fur Fur { get; set; } = Fur.Short;
        [EnumDataType(typeof(YesNo))] public YesNo Vaccinated { get; set; } = YesNo.Yes;
        [EnumDataType(typeof(YesNo))] public YesNo Dewormed { get; set; } = YesNo.Yes;
        [EnumDataType(typeof(YesNo))] public YesNo Sterilized { get; set; } = YesNo.Yes;
        [EnumDataType(typeof(Health))] public Health Health { get; set; } = Health.Healthy;
        public bool HasFee { get; set; }
        [Range(0, 50, ErrorMessage = "From 0 to 50.")] public int Photos { get; set; }
        [StringLength(3000, ErrorMessage = "That’s a lot to love! Up to 3,000 characters, please.")] public string? Story { get; set; }

        public int AgeMonths => (Age ?? 0) * (AgeIn == "years" ? 12 : 1);

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (AgeIn == "years" && Age > 100) yield return new("Please check the age.", [nameof(Age)]);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (Arrived > today.AddDays(1) || Arrived < today.AddYears(-30)) yield return new("Please check the date.", [nameof(Arrived)]);
        }
    }

    [BindProperty] public Form Input { get; set; } = new();
    [TempData] public string? Said { get; set; }

    private static readonly string[] Looks = ["#dca566 #a9703a #fff3df", "#8d8f94 #6b6d73 #eceef0", "#e39a55 #c47831 #ffeeda", "#6b5a50 #45372f #d8c4ae", "#f1e4d1 #8b6b55 #fffaf2"];

    public void OnGet()
    {
        Input.Arrived = DateOnly.FromDateTime(DateTime.UtcNow);
        Input.BreedId = Breeds.MixedDog;
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        var f = Input;
        var pet = new Pet
        {
            Name = f.Name.Trim(), Kind = f.Kind, AgeMonths = f.AgeMonths, BreedId = Breeds.Find(f.BreedId, f.Kind)?.Id ?? 0,
            KindOrBreed = f.Kind is Kind.Dog or Kind.Cat ? null : f.KindOrBreed?.Trim(), Gender = f.Gender, HowMany = f.HowMany,
            Size = f.Size, Fur = f.Fur, Vaccinated = f.Vaccinated, Dewormed = f.Dewormed, Sterilized = f.Sterilized, Health = f.Health,
            HasFee = f.HasFee, Photos = f.Photos, Story = f.Story?.Trim() ?? "", Arrived = f.Arrived,
            Look = Looks[Random.Shared.Next(Looks.Length)]
        };
        if (!rescue.Add(pet))
        {
            ModelState.AddModelError("", "This demo rescue is full. Use Start over at the top to make room.");
            return Page();
        }
        Said = $"{pet.Name} is on your list.";
        return RedirectToPage("/Index");
    }
}
