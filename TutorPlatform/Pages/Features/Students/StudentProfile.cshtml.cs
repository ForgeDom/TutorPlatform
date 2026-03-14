using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using TutorPlatform.Features.Students.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Students;

public class StudentProfileModel : PageModel
{
    private readonly StudentService _studentService;
    public StudentProfileModel(StudentService studentService) => _studentService = studentService;

    [BindProperty]
    public Student Student { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var student = await _studentService.GetByUserIdAsync(userId);
        if (student == null) return RedirectToPage("/Index");
        Student = student;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await _studentService.UpdateAsync(Student);
        TempData["Success"] = "Профіль оновлено!";
        return RedirectToPage();
    }
}
