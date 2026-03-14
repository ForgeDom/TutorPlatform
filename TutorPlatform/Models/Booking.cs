using System.ComponentModel.DataAnnotations;

namespace TutorPlatform.Models;

public class Booking
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Репетитор обов'язковий")]
    [Display(Name = "Репетитор")]
    public int TutorId { get; set; }

    [Required(ErrorMessage = "Учень обов'язковий")]
    [Display(Name = "Учень")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Предмет обов'язковий")]
    [Display(Name = "Предмет")]
    public int SubjectId { get; set; }

    [Required(ErrorMessage = "Дата заняття обов'язкова")]
    [Display(Name = "Дата та час заняття")]
    public DateTime SessionDate { get; set; }

    [Range(15, 480, ErrorMessage = "Тривалість має бути від 15 до 480 хвилин")]
    [Display(Name = "Тривалість (хвилин)")]
    public int DurationMinutes { get; set; } = 60;

    [Range(0, 100000, ErrorMessage = "Ціна має бути від 0 до 100000")]
    [Display(Name = "Загальна ціна (грн)")]
    public decimal TotalPrice { get; set; }

    [Required(ErrorMessage = "Статус обов'язковий")]
    [Display(Name = "Статус")]
    public string Status { get; set; } = "Pending";

    [MaxLength(500, ErrorMessage = "Максимум 500 символів")]
    [Display(Name = "Примітки")]
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Tutor Tutor { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;

    public override string ToString() =>
        $"Booking #{Id} | {Tutor?.FullName} + {Student?.FullName} | {SessionDate:dd.MM.yyyy HH:mm} | {Status} | {TotalPrice} грн";
}
