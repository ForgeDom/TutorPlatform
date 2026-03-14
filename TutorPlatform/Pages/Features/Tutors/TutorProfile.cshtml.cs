using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using TutorPlatform.Features.Tutors.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Tutors;

public class TutorProfileModel : PageModel
{
    private readonly TutorService _tutorService;
    public TutorProfileModel(TutorService tutorService) => _tutorService = tutorService;

    [BindProperty]
    public Tutor Tutor { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var tutor = await _tutorService.GetByUserIdAsync(userId);
        if (tutor == null) return RedirectToPage("/Index");
        Tutor = tutor;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await _tutorService.UpdateAsync(Tutor);
        TempData["Success"] = "Профіль оновлено!";
        return RedirectToPage();
    }
}
