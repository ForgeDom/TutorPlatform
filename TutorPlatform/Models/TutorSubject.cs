using System.ComponentModel.DataAnnotations;

namespace TutorPlatform.Models;

public class TutorSubject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Репетитор обов'язковий")]
    [Display(Name = "Репетитор")]
    public int TutorId { get; set; }

    [Required(ErrorMessage = "Предмет обов'язковий")]
    [Display(Name = "Предмет")]
    public int SubjectId { get; set; }

    [Required(ErrorMessage = "Рівень обов'язковий")]
    [Display(Name = "Рівень володіння")]
    public string ProficiencyLevel { get; set; } = "Intermediate";

    [Range(0, 10000, ErrorMessage = "Ціна має бути від 0 до 10000")]
    [Display(Name = "Індивідуальна ціна (грн)")]
    public decimal CustomRate { get; set; }

    // Navigation properties
    public virtual Tutor Tutor { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;

    public override string ToString() =>
        $"TutorSubject: {Tutor?.FullName} -> {Subject?.Name} | Level: {ProficiencyLevel} | Rate: {CustomRate} грн/год";
}
