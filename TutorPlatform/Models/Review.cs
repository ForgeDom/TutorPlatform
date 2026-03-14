using System.ComponentModel.DataAnnotations;

namespace TutorPlatform.Models;

public class Review
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Репетитор обов'язковий")]
    [Display(Name = "Репетитор")]
    public int TutorId { get; set; }

    [Required(ErrorMessage = "Учень обов'язковий")]
    [Display(Name = "Учень")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Оцінка обов'язкова")]
    [Range(1, 5, ErrorMessage = "Оцінка має бути від 1 до 5")]
    [Display(Name = "Оцінка")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Коментар обов'язковий")]
    [MinLength(10, ErrorMessage = "Мінімум 10 символів")]
    [MaxLength(1000, ErrorMessage = "Максимум 1000 символів")]
    [Display(Name = "Коментар")]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsApproved { get; set; } = false;

    public int? BookingId { get; set; }
    // Navigation properties
    public virtual Tutor Tutor { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;

    public override string ToString() =>
        $"Review #{Id} | {Tutor?.FullName} | Rating: {Rating}/5 | {CreatedAt:dd.MM.yyyy} | Approved: {IsApproved}";
}
