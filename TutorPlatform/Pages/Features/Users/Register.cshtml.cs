using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TutorPlatform.Features.Users.Services;

namespace TutorPlatform.Pages.Features.Users;

public class RegisterModel : PageModel
{
    private readonly UserService _userService;
    public RegisterModel(UserService userService) => _userService = userService;

    [BindProperty, Required(ErrorMessage = "Ім'я обов'язкове"), MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Прізвище обов'язкове"), MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Email обов'язковий"), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Пароль обов'язковий"), MinLength(6, ErrorMessage = "Мінімум 6 символів")]
    public string Password { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Підтвердіть пароль")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Оберіть роль")]
    public string Role { get; set; } = "Student";

    // Поля Student — без Range, перевіряємо вручну тільки якщо роль Student
    [BindProperty]
    public int Age { get; set; }

    [BindProperty]
    public string EducationLevel { get; set; } = "Школяр";

    // Поля Tutor — без Range, перевіряємо вручну тільки якщо роль Tutor
    [BindProperty]
    public decimal HourlyRate { get; set; }

    [BindProperty]
    public int ExperienceYears { get; set; }

    [BindProperty, MaxLength(1000)]
    public string Bio { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        // Прибираємо помилки валідації для полів іншої ролі
        if (Role == "Tutor")
        {
            ModelState.Remove(nameof(Age));
            ModelState.Remove(nameof(EducationLevel));
        }
        else if (Role == "Student")
        {
            ModelState.Remove(nameof(HourlyRate));
            ModelState.Remove(nameof(ExperienceYears));
            ModelState.Remove(nameof(Bio));
        }

        if (!ModelState.IsValid)
        {
            ErrorMessage = "Перевірте правильність заповнення форми.";
            return Page();
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Паролі не співпадають.";
            return Page();
        }

        // Ручна валідація залежно від ролі
        if (Role == "Student" && (Age < 5 || Age > 100))
        {
            ErrorMessage = "Вік має бути від 5 до 100.";
            return Page();
        }

        if (Role == "Tutor" && (HourlyRate < 0 || HourlyRate > 10000))
        {
            ErrorMessage = "Ціна має бути від 0 до 10000.";
            return Page();
        }

        var (success, error) = await _userService.RegisterAsync(
            firstName: FirstName,
            lastName: LastName,
            email: Email,
            password: Password,
            role: Role,
            hourlyRate: HourlyRate,
            experienceYears: ExperienceYears,
            bio: Bio,
            age: Age,
            educationLevel: EducationLevel
        );

        if (!success)
        {
            ErrorMessage = error;
            return Page();
        }

        return Role switch
        {
            "Tutor"   => RedirectToPage("/Features/Tutors/TutorDashboard"),
            "Student" => RedirectToPage("/Features/Students/StudentDashboard"),
            _         => RedirectToPage("/Index")
        };
    }
}
