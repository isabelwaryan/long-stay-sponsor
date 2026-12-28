using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>Serves a pet's photo, only to the visitor whose practice rescue it's in.</summary>
[ResponseCache(NoStore = true)]
public sealed class PhotoModel(Rescue rescue) : PageModel
{
    public IActionResult OnGet(Guid id)
    {
        if (rescue.Find(id)?.Photo is not { } photo) return NotFound();
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(photo.Bytes, photo.ContentType);
    }
}
