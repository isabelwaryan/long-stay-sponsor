using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using TreatJar.Data;

namespace TreatJar.Pages;

/// <summary>Three short questions, open to anyone. It never asks who they are.</summary>
[EnableRateLimiting("few posts")]
public sealed class FeedbackModel(FeedbackBox box, TimeProvider clock) : PageModel
{
    public static readonly (Trying Key, string Label)[] Roles = [(Trying.Rescue, "As a rescue"), (Trying.Sponsor, "As a sponsor"), (Trying.Looking, "Just looking")];

    public sealed class Form
    {
        [Required(ErrorMessage = "Please pick one."), EnumDataType(typeof(Trying), ErrorMessage = "Please pick one.")] public Trying? As { get; set; }
        [StringLength(1500, ErrorMessage = "Up to 1,500 characters, please.")] public string? Confusing { get; set; }
        [StringLength(1500, ErrorMessage = "Up to 1,500 characters, please.")] public string? Liked { get; set; }
    }

    [BindProperty] public Form Input { get; set; } = new();
    /// <summary>A box people can't see. Programs that fill in every box give themselves away.</summary>
    [BindProperty] public string? Website { get; set; }
    [TempData] public bool Sent { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        var (confusing, liked) = (Input.Confusing?.Trim() ?? "", Input.Liked?.Trim() ?? "");
        if (ModelState.IsValid && confusing == "" && liked == "") ModelState.AddModelError("", "Write a few words in either box, then send it.");
        if (!ModelState.IsValid) return Page();
        if (string.IsNullOrEmpty(Website) && !box.Add(new(clock.GetUtcNow().UtcDateTime, Input.As!.Value, confusing, liked)))
        {
            ModelState.AddModelError("", "Sorry, we can’t take any more answers right now.");
            return Page();
        }
        Sent = true;
        return RedirectToPage();
    }
}
