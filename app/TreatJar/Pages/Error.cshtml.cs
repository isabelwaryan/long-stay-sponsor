using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TreatJar.Pages;

/// <summary>Shown for any problem, including one with a form's own security token, so it mustn't ask for that token.</summary>
[IgnoreAntiforgeryToken]
[ResponseCache(NoStore = true)]
public sealed class ErrorModel : PageModel
{
    public string Title { get; private set; } = "Something went wrong";
    public string Help { get; private set; } = "Sorry about that. Please go back and try again.";

    public void OnGet(int? code) => Say(code);
    public void OnPost(int? code) => Say(code);

    private void Say(int? code) => (Title, Help) = code switch
    {
        404 => ("We can’t find that page", "The address may have a typo, or the page may not be here any more."),
        413 => ("That was too big to send", "Please go back and try a smaller photo."),
        400 => ("That didn’t go through", "The page may have been open a long while. Please go back, refresh it and try again."),
        _ => (Title, Help)
    };
}
