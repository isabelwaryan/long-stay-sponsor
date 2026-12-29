using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QRCoder;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>
/// A card to print for a kennel, a flyer or an adoption table: the pet's picture and a QR code that opens their page.
/// The code is made here, so nothing is sent to another company.
/// </summary>
public sealed class CardModel(DemoRescues rescues, SamplePages samples, IConfiguration settings) : PageModel
{
    public Pet Pet { get; private set; } = null!;
    public string RescueName { get; private set; } = "";
    public bool IsMine { get; private set; }
    public bool IsSample { get; private set; }
    public string Id { get; private set; } = "";

    /// <summary>A printed code can't be corrected, so it always uses the public address (this one, when run locally).</summary>
    public string Address => $"{settings["PublicAddress"] ?? $"{Request.Scheme}://{Request.Host}"}/Meet/{Id}";

    private bool Found(string id)
    {
        if (samples.Find(id) is { Page: not null } sample)
        {
            (Pet, RescueName, IsSample, Id) = (sample, SamplePages.RescueName, true, id.ToLowerInvariant());
            return true;
        }
        if (!Guid.TryParse(id, out var petId) || rescues.Shared(petId) is not { } shared) return false;
        (Pet, RescueName, Id) = (shared.Pet, shared.Rescue.Name, petId.ToString());
        IsMine = rescues.Existing(HttpContext) == shared.Rescue;
        return Pet.Place != Place.WentHome;
    }

    public IActionResult OnGet(string id) => Found(id) ? Page() : RedirectToPage("/Meet", new { id });

    /// <summary>The code on its own, as a picture. Level Q still scans with about a quarter of it scuffed.</summary>
    public IActionResult OnGetCode(string id, bool save = false)
    {
        if (!Found(id)) return NotFound();
        using var code = QRCodeGenerator.GenerateQrCode(Address, QRCodeGenerator.ECCLevel.Q);
        using var png = new PngByteQRCode(code);
        var picture = png.GetGraphic(20);
        return save ? File(picture, "image/png", $"{Pet.Name} QR code.png") : File(picture, "image/png");
    }
}
