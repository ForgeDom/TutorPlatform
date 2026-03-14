using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using TutorPlatform.Features.Bookings.Services;
using TutorPlatform.Features.Reviews.Services;
using TutorPlatform.Features.Students.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Students;

public class StudentDashboardModel : PageModel
{
    private readonly StudentService _studentService;
    private readonly BookingService _bookingService;
    private readonly ReviewService _reviewService;

    public StudentDashboardModel(
        StudentService studentService,
        BookingService bookingService,
        ReviewService reviewService)
    {
        _studentService = studentService;
        _bookingService = bookingService;
        _reviewService = reviewService;
    }

    public Student? Student { get; set; }
    public List<Booking> Bookings { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();

    [BindProperty]
    public Review Review { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostReviewAsync()
    {
        if (Review.Rating < 1 || Review.Rating > 5)
        {
            TempData["Error"] = "Оберіть оцінку від 1 до 5.";
            return RedirectToPage();
        }
        await _reviewService.CreateAsync(Review);
        TempData["Success"] = "Відгук надіслано на модерацію!";
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        Student = await _studentService.GetByUserIdAsync(userId);
        if (Student == null) return;

        Bookings = await _bookingService.GetByStudentIdAsync(Student.Id);
        Reviews = await _reviewService.GetByStudentIdAsync(Student.Id);
    }
}
