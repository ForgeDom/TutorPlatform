using System.ComponentModel.DataAnnotations;

namespace TutorPlatform.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ім'я обов'язкове")]
    [MaxLength(100, ErrorMessage = "Максимум 100 символів")]
    [Display(Name = "Ім'я")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Прізвище обов'язкове")]
    [MaxLength(100, ErrorMessage = "Максимум 100 символів")]
    [Display(Name = "Прізвище")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обов'язковий")]
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    [MaxLength(200)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Невірний формат телефону")]
    [MaxLength(20)]
    [Display(Name = "Телефон")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вік обов'язковий")]
    [Range(5, 100, ErrorMessage = "Вік має бути від 5 до 100")]
    [Display(Name = "Вік")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Рівень освіти обов'язковий")]
    [Display(Name = "Рівень освіти")]
    public string EducationLevel { get; set; } = "Школяр";

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Зв'язок з AppUser
    public string? UserId { get; set; }

    // Navigation properties
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString() =>
        $"Student: {FullName} | Email: {Email} | Education: {EducationLevel} | Age: {Age}";
}
