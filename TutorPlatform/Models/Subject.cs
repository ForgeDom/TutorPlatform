using System.ComponentModel.DataAnnotations;

namespace TutorPlatform.Models;

public class Subject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва обов'язкова")]
    [MaxLength(100, ErrorMessage = "Максимум 100 символів")]
    [Display(Name = "Назва")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Максимум 500 символів")]
    [Display(Name = "Опис")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Категорія обов'язкова")]
    [Display(Name = "Категорія")]
    public string Category { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<TutorSubject> TutorSubjects { get; set; } = new List<TutorSubject>();
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public override string ToString() =>
        $"Subject: {Name} | Category: {Category} | {Description}";
}
