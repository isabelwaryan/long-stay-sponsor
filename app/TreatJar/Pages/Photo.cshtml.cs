using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>Serves a pet's photo: to the visitor whose practice rescue it's in, and to anyone once the pet's page is up.</summary>
[ResponseCache(NoStore = true)]
public sealed class PhotoModel(DemoRescues rescues) : PageModel
{
    public IActionResult OnGet(Guid id)
    {
        var pet = rescues.Existing(HttpContext)?.Find(id) ?? rescues.Shared(id)?.Pet;
        if (pet?.Photo is not { } photo) return NotFound();
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(photo.Bytes, photo.ContentType);
    }
}
