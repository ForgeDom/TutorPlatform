using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TutorPlatform.Models;

public class AppUser : IdentityUser
{
    [Required(ErrorMessage = "Ім'я обов'язкове")]
    [MaxLength(100, ErrorMessage = "Максимум 100 символів")]
    [Display(Name = "Ім'я")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Прізвище обов'язкове")]
    [MaxLength(100, ErrorMessage = "Максимум 100 символів")]
    [Display(Name = "Прізвище")]
    public string LastName { get; set; } = string.Empty;

    // "Admin" | "Tutor" | "Student"
    public string Role { get; set; } = "Student";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString() =>
        $"User: {FullName} | Email: {Email} | Role: {Role} | Registered: {CreatedAt:dd.MM.yyyy}";
}
