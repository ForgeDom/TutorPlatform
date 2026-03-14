using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Features.Bookings.Services;
using TutorPlatform.Features.Students.Services;
using TutorPlatform.Features.Subjects.Services;
using TutorPlatform.Features.Tutors.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Students;

public class FindTutorsModel : PageModel
{
    private readonly TutorService _tutorService;
    private readonly StudentService _studentService;
    private readonly BookingService _bookingService;
    private readonly SubjectService _subjectService;
    private readonly ApplicationDbContext _db;

    public FindTutorsModel(
        TutorService tutorService, StudentService studentService,
        BookingService bookingService, SubjectService subjectService,
        ApplicationDbContext db)
    {
        _tutorService = tutorService;
        _studentService = studentService;
        _bookingService = bookingService;
        _subjectService = subjectService;
        _db = db;
    }

    public List<Tutor> Tutors { get; set; } = new();
    public SelectList SubjectSelectList { get; set; } = null!;
    public int CurrentStudentId { get; set; }

    [BindProperty]
    public Booking Booking { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Booking.SubjectId == 0)
        {
            TempData["Error"] = "Оберіть предмет.";
            return RedirectToPage();
        }

        if (Booking.SessionDate == default)
        {
            TempData["Error"] = "Вкажіть дату заняття.";
            return RedirectToPage();
        }
        // Підставляємо StudentId з поточного юзера
        var student = await _studentService.GetByUserIdAsync(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "");
        if (student == null) return RedirectToPage("/Features/Users/Login");

        Booking.StudentId = student.Id;
        Booking.Status = "Pending";
        Booking.Notes = Booking.Notes ?? string.Empty;

        var tutor = await _tutorService.GetByIdAsync(Booking.TutorId);
        if (tutor != null)
            Booking.TotalPrice = tutor.HourlyRate * Booking.DurationMinutes / 60;

        await _bookingService.CreateAsync(Booking);
        TempData["Success"] = "Заняття успішно заброньовано!";
        return RedirectToPage();
    }

    public Dictionary<int, List<object>> TutorSubjectsMap { get; set; } = new();

    private async Task LoadAsync()
    {
        Tutors = await _db.Tutors
            .Where(t => t.IsActive)
            .Include(t => t.Reviews)
            .Include(t => t.TutorSubjects)
                .ThenInclude(ts => ts.Subject)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        TutorSubjectsMap = Tutors.ToDictionary(
            t => t.Id,
            t => t.TutorSubjects
                .Where(ts => ts.Subject != null)
                .Select(ts => (object)new
                {
                    id = ts.Subject!.Id,
                    name = ts.Subject.Name,
                    rate = ts.CustomRate > 0 ? ts.CustomRate : t.HourlyRate
                })
                .ToList()
        );

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
        var student = await _studentService.GetByUserIdAsync(userId);
        CurrentStudentId = student?.Id ?? 0;
    }
}
