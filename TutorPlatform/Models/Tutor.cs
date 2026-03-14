using System.ComponentModel.DataAnnotations;

namespace TutorPlatform.Models;

public class Tutor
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

    [MaxLength(1000, ErrorMessage = "Максимум 1000 символів")]
    [Display(Name = "Про себе")]
    public string Bio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ціна обов'язкова")]
    [Range(0, 10000, ErrorMessage = "Ціна має бути від 0 до 10000")]
    [Display(Name = "Ціна за годину (грн)")]
    public decimal HourlyRate { get; set; }

    [Required(ErrorMessage = "Досвід обов'язковий")]
    [Range(0, 60, ErrorMessage = "Досвід має бути від 0 до 60 років")]
    [Display(Name = "Досвід (років)")]
    public int ExperienceYears { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Зв'язок з AppUser
    public string? UserId { get; set; }

    // Navigation properties
    public virtual ICollection<TutorSubject> TutorSubjects { get; set; } = new List<TutorSubject>();
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString() =>
        $"Tutor: {FullName} | Email: {Email} | Rate: {HourlyRate} грн/год | Experience: {ExperienceYears} р.";
}
