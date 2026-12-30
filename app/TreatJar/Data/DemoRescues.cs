using System.Collections.Concurrent;

namespace TreatJar.Data;

/// <summary>One visitor's practice rescue.</summary>
public sealed class Rescue(IEnumerable<Pet> pets)
{
    public const int MostPets = 60;
    public const string Gone = "That pet isn’t here any more. Practice pets are forgotten after a day, so you have a fresh list.";
    private readonly Lock _lock = new();
    private List<Pet> _pets = [.. pets];

    public string Name => SamplePages.RescueName;
    internal DateTimeOffset Made, LastUsed;
    internal bool Changed;      // has this visitor done anything besides look?

    public IReadOnlyList<Pet> Pets { get { lock (_lock) return [.. _pets]; } }
    public Pet? Find(Guid id) => Pets.FirstOrDefault(p => p.Id == id);
    public bool Add(Pet pet) { lock (_lock) { if (_pets.Count >= MostPets) return false; _pets.Insert(0, pet); return true; } }
    public void StartOver() { lock (_lock) _pets = [.. DemoPets.Make(DateOnly.FromDateTime(DateTime.UtcNow))]; }
}

/// <summary>
/// Every visitor gets their own practice rescue with the same made-up pets, so nobody sees what anyone else typed.
/// Kept in memory only: it's gone a day after it was made, or when the app restarts.
/// </summary>
public sealed class DemoRescues(TimeProvider clock)
{
    private const string Cookie = "treatjar-demo";
    private const int MostRescues = 1000;
    private static readonly TimeSpan Keep = TimeSpan.FromDays(1);
    private readonly ConcurrentDictionary<Guid, Rescue> _rescues = new();
    private readonly Lock _room = new();

    public Rescue For(HttpContext http)
    {
        var rescue = Existing(http);
        if (rescue is null)
        {
            MakeRoom();
            var id = Guid.NewGuid();     // always a new one: never trust an id the visitor made up
            rescue = _rescues[id] = new Rescue(DemoPets.Make(DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))) { Made = clock.GetUtcNow() };
            http.Response.Cookies.Append(Cookie, id.ToString(), new CookieOptions
            {
                HttpOnly = true, Secure = http.Request.IsHttps, SameSite = SameSiteMode.Lax, IsEssential = true, MaxAge = Keep
            });
        }
        rescue.LastUsed = clock.GetUtcNow();
        if (HttpMethods.IsPost(http.Request.Method)) rescue.Changed = true;
        return rescue;
    }

    /// <summary>The visitor's own rescue if they have one. Someone who only followed a link doesn't.</summary>
    public Rescue? Existing(HttpContext http) =>
        Guid.TryParse(http.Request.Cookies[Cookie], out var id) && _rescues.TryGetValue(id, out var rescue) && !IsOver(rescue) ? rescue : null;

    private bool IsOver(Rescue rescue) => clock.GetUtcNow() - rescue.Made >= Keep;

    /// <summary>Forgets every rescue that has had its day, photos and all.</summary>
    public void Forget()
    {
        foreach (var (id, rescue) in _rescues) if (IsOver(rescue)) _rescues.TryRemove(id, out _);
    }

    /// <summary>
    /// A pet whose page has been put up, in anyone's rescue: this is what a shared link opens. The pet's id is a long
    /// random one, so a page is found only through its link, and nothing else in that rescue can be reached from it.
    /// </summary>
    public (Pet Pet, SponsorPage Page, Rescue Rescue)? Shared(Guid petId)
    {
        foreach (var rescue in _rescues.Values)
            if (!IsOver(rescue) && rescue.Find(petId) is { Place: Place.HasPage or Place.WentHome, Page: { } page } pet)
            {
                rescue.LastUsed = clock.GetUtcNow();
                return (pet, page, rescue);
            }
        return null;
    }

    /// <summary>Photos live in memory too, so when there are too many, the rescues left longest lose theirs first.</summary>
    public void MakeRoomForPhotos(Rescue keep)
    {
        const long mostBytes = 50_000_000;
        var withPhotos = _rescues.Values.Select(r => (Rescue: r, Bytes: r.Pets.Sum(p => (long)(p.Photo?.Bytes.Length ?? 0)))).Where(r => r.Bytes > 0).ToList();
        var total = withPhotos.Sum(r => r.Bytes);
        foreach (var (rescue, bytes) in withPhotos.Where(r => r.Rescue != keep).OrderBy(r => r.Rescue.LastUsed))
        {
            if (total <= mostBytes) return;
            foreach (var pet in rescue.Pets) pet.Photo = null;
            total -= bytes;
        }
    }

    private void MakeRoom()
    {
        if (_rescues.Count < MostRescues) return;
        lock (_room)
        {
            Forget();
            // ToArray takes one steady copy: sorting the live collection fails when others are being added.
            // Robots make lots of rescues and never use them, so those go before anyone's real work.
            var all = _rescues.ToArray();
            foreach (var (id, _) in all.OrderBy(r => r.Value.Changed).ThenBy(r => r.Value.LastUsed).Take(all.Length - MostRescues + 20)) _rescues.TryRemove(id, out _);
        }
    }
}

/// <summary>Clears out finished rescues every few minutes, so "forgotten after a day" is true even when nobody visits.</summary>
public sealed class Forgetter(DemoRescues rescues) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(10));
        while (await timer.WaitForNextTickAsync(stop)) rescues.Forget();
    }
}

/// <summary>The made-up pets everyone starts with. Which ones are suggested, and why, is worked out by the model.</summary>
public static class DemoPets
{
    private const string Biscuit = "Biscuit greets everyone with a full-body wag and has never met a sunny spot he didn’t like. Tennis balls are his whole world.";
    private const string Maple = "Maple has the softest coat and the loudest purr in the building. She likes slow mornings, warm laundry and a chin scratch before breakfast.";
    private const string Poppy = "Poppy does a happy little leap whenever she hears the salad drawer open. She likes cardboard castles, fresh parsley and a quiet friend to sit beside.";

    private const string Walter = "Walter is a gentleman with a gray muzzle and excellent manners. He likes a slow stroll, a good nap and any biscuit you were about to finish.";
    private const string Tilly = "Tilly takes a minute to say hello, and then she’s your shadow. Bring a squeaky toy and you’ll have a friend for the afternoon.";
    private const string Jasper = "Jasper has opinions about everything and shares them all. He plays fetch with bottle caps and always brings them back.";
    private const string Willow = "Willow watches from her favorite shelf until she’s sure of you. Then comes a slow blink, which is her way of saying you’re all right.";
    private const string Pickle = "Pickle whistles the same three notes every morning and waits for you to answer. A sprig of millet makes him dance.";
    private const string Hazel = "Hazel squeaks the moment she hears a cucumber being sliced. She likes a cozy tunnel, a soft voice and dinner right on time.";

    public static IEnumerable<Pet> Make(DateOnly today) =>
    [
        new() { Name = "Duke", Kind = Kind.Dog, AgeMonths = 72, BreedId = 307, Gender = Gender.Male, Size = GrownSize.Large, Photos = 4, Arrived = today.AddDays(-125), Look = "#6b5a50 #45372f #d8c4ae",
            Story = "Duke is a gentle old soul who leans on your legs when he wants a scratch. He walks nicely on a lead and naps through thunderstorms." },
        new() { Name = "Rosie", Kind = Kind.Dog, AgeMonths = 36, BreedId = 307, Photos = 1, Arrived = today.AddDays(-15), Look = "#e9c79a #b98a55 #fff6e8",
            Story = "Rosie loves everyone she meets, and her tail never stops. She knows sit and paw and is learning to wait at the door for her walk." },
        new() { Name = "Olive", Kind = Kind.Cat, AgeMonths = 24, BreedId = 266, Photos = 3, Arrived = today.AddDays(-22), Look = "#8d8f94 #6b6d73 #eceef0", Story = "Quiet and sweet. Likes windows." },
        new() { Name = "Pepper", Kind = Kind.Cat, AgeMonths = 7, BreedId = 266, Photos = 0, Arrived = today.AddDays(-5), Look = "#3f3a3c #2b2729 #5a5456", Story = "Pepper chases her own tail and always wins." },
        new() { Name = "Clover", Kind = Kind.Rabbit, KindOrBreed = "House rabbit", AgeMonths = 12, Photos = 3, Arrived = today.AddDays(-95), Look = "#cbb299 #a98c70 #fff6ea", Story = "Clover hops over for parsley." },
        MakeBiscuit(today),
        MakeMaple(today),
        new() { Name = "Sunny", Kind = Kind.Dog, AgeMonths = 2, BreedId = 109, Gender = Gender.Male, Size = GrownSize.Large, Fur = Fur.Medium, Sterilized = YesNo.No, Photos = 6, Arrived = today.AddDays(-7), Look = "#f0c67c #d9a24e #fff2d6",
            Story = "Sunny is a bundle of paws and enthusiasm. He sleeps with his toy duck and wakes up ready to meet the whole world." },
        new() { Name = "Noodle", Kind = Kind.Cat, AgeMonths = 2, BreedId = 292, Sterilized = YesNo.No, Photos = 5, Arrived = today.AddDays(-14), Look = "#f1e4d1 #8b6b55 #fffaf2",
            Story = "Noodle talks all day long and will tell you exactly when dinner is late. She loves laps, sunny spots and her brother’s ears." },
        new() { Name = "Kiwi", Kind = Kind.Bird, KindOrBreed = "Parakeet", AgeMonths = 12, Photos = 2, Arrived = today.AddDays(-21), Look = "#8fcf5b #5fa03a #f7e04d", Story = "Kiwi whistles along with the kettle." }
    ];

    public static IEnumerable<Pet> Samples(DateOnly today) =>
    [
        MakeBiscuit(today),
        MakeMaple(today),
        new() { Name = "Poppy", Rescue = SamplePages.SmallRescue, Kind = Kind.Rabbit, KindOrBreed = "House rabbit", AgeMonths = 18, Photos = 3, Arrived = today.AddDays(-110), Look = "#d9b08c #b98a66 #fff6ea",
            Place = Place.HasPage, Given = 24, Story = Poppy, Page = new(Poppy, 32, 18, 10, Traits.Playful | Traits.Calm | Traits.Snacks) },
        new() { Name = "Walter", Kind = Kind.Dog, AgeMonths = 108, BreedId = 20, Gender = Gender.Male, Photos = 3, Arrived = today.AddDays(-160), Look = "#c98f55 #7a4a2a #fff6ea",
            Place = Place.HasPage, Given = 52, Story = Walter, Page = new(Walter, 55, 60, 10, Traits.Calm | Traits.Cuddly | Traits.Snacks) },
        new() { Name = "Tilly", Kind = Kind.Dog, AgeMonths = 30, BreedId = 218, Photos = 4, Arrived = today.AddDays(-102), Look = "#b9a48c #7d6853 #f7efe2",
            Place = Place.HasPage, Given = 35, Story = Tilly, Page = new(Tilly, 40, 35, 10, Traits.Shy | Traits.Playful | Traits.Cuddly) },
        new() { Name = "Jasper", Rescue = SamplePages.CatRescue, Kind = Kind.Cat, AgeMonths = 28, BreedId = 292, Gender = Gender.Male, Photos = 4, Arrived = today.AddDays(-98), Look = "#efe0ca #7d5f4c #fffaf2",
            Place = Place.HasPage, Given = 30, Story = Jasper, Page = new(Jasper, 38, 27, 10, Traits.Talkative | Traits.Playful) },
        new() { Name = "Willow", Rescue = SamplePages.CatRescue, Kind = Kind.Cat, AgeMonths = 84, BreedId = 266, Photos = 3, Arrived = today.AddDays(-140), Look = "#9a9ca3 #70727a #f0f1f3",
            Place = Place.HasPage, Given = 41, Story = Willow, Page = new(Willow, 40, 45, 10, Traits.Shy | Traits.Calm) },
        new() { Name = "Pickle", Rescue = SamplePages.SmallRescue, Kind = Kind.Bird, KindOrBreed = "Cockatiel", AgeMonths = 36, Gender = Gender.Male, Photos = 2, Arrived = today.AddDays(-75), Look = "#f3dd6b #b9b9b4 #f2a35e",
            Place = Place.HasPage, Given = 12, Story = Pickle, Page = new(Pickle, 20, 15, 10, Traits.Talkative | Traits.Snacks) },
        new() { Name = "Hazel", Rescue = SamplePages.SmallRescue, Kind = Kind.Other, KindOrBreed = "Guinea pig", AgeMonths = 14, Photos = 3, Arrived = today.AddDays(-88), Look = "#b57b4c #7f5130 #fff3e2",
            Place = Place.HasPage, Given = 16, Story = Hazel, Page = new(Hazel, 24, 12, 9, Traits.Shy | Traits.Snacks | Traits.Talkative) }
    ];

    private static Pet MakeBiscuit(DateOnly today) =>
        new() { Name = "Biscuit", Kind = Kind.Dog, AgeMonths = 24, BreedId = 307, Gender = Gender.Male, Photos = 5, Arrived = today.AddDays(-128), Look = "#dca566 #a9703a #fff3df",
            Place = Place.HasPage, Given = 78, Drawing = "/img/biscuit.svg", Story = Biscuit, Page = new(Biscuit, 60, 45, 15, Traits.Playful | Traits.Cuddly) };

    private static Pet MakeMaple(DateOnly today) =>
        new() { Name = "Maple", Kind = Kind.Cat, AgeMonths = 60, BreedId = 264, Fur = Fur.Long, Photos = 4, Arrived = today.AddDays(-185), Look = "#e39a55 #c47831 #ffeeda",
            Place = Place.HasPage, Given = 90, Story = Maple, Page = new(Maple, 40, 35, 15, Traits.Calm | Traits.Cuddly) };
}
