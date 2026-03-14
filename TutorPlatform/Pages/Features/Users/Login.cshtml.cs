using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TutorPlatform.Features.Users.Services;

namespace TutorPlatform.Pages.Features.Users;

public class LoginModel : PageModel
{
    private readonly UserService _userService;
    public LoginModel(UserService userService) => _userService = userService;

    [BindProperty, Required(ErrorMessage = "Email обов'язковий"), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Пароль обов'язковий")]
    public string Password { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var (success, role) = await _userService.LoginAsync(Email, Password);
        if (!success)
        {
            ErrorMessage = "Невірний email або пароль.";
            return Page();
        }

        // Редірект залежно від ролі
        return role switch
        {
            "Admin"   => RedirectToPage("/Features/Tutors/Tutors"),
            "Tutor"   => RedirectToPage("/Features/Tutors/TutorDashboard"),
            "Student" => RedirectToPage("/Features/Students/StudentDashboard"),
            _         => RedirectToPage("/Index")
        };
    }
}
