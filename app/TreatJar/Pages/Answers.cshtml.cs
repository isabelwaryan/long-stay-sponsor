using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>
/// Where the owner reads the feedback. It opens with the FeedbackKey setting, which lives only on the server (never in the
/// code). With no key set, or a short one, the page doesn't exist. Nothing is remembered: the key is typed each time.
/// </summary>
[EnableRateLimiting("few posts"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AnswersModel(FeedbackBox box, IConfiguration settings) : PageModel
{
    public List<Answer>? Answers { get; private set; }
    public bool Wrong { get; private set; }
    private string? Key => settings["FeedbackKey"] is { Length: >= 12 } key ? key : null;

    public IActionResult OnGet() => Key is null ? NotFound() : Page();

    public IActionResult OnPost(string? key)
    {
        if (Key is null) return NotFound();
        // Compares every byte each time, so how long it takes gives nothing away
        if (CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(key ?? "")), SHA256.HashData(Encoding.UTF8.GetBytes(Key)))) Answers = box.All();
        else Wrong = true;
        return Page();
    }
}
