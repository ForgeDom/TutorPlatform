using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TutorPlatform.Data;
using TutorPlatform.Features.Bookings.Services;
using TutorPlatform.Features.Reviews.Services;
using TutorPlatform.Features.Tutors.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Tutors;

public class TutorDashboardModel : PageModel
{
    private readonly TutorService _tutorService;
    private readonly BookingService _bookingService;
    private readonly ReviewService _reviewService;
    private readonly ApplicationDbContext _db;

    public TutorDashboardModel(
        TutorService tutorService, BookingService bookingService,
        ReviewService reviewService, ApplicationDbContext db)
    {
        _tutorService = tutorService;
        _bookingService = bookingService;
        _reviewService = reviewService;
        _db = db;
    }

    public Tutor? Tutor { get; set; }
    public List<Booking> Bookings { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadAsync();
        return Page();
    }

    // Репетитор підтверджує / скасовує / завершує заняття
    public async Task<IActionResult> OnPostUpdateStatusAsync(int bookingId, string newStatus)
    {
        var booking = await _db.Bookings.FindAsync(bookingId);
        if (booking != null)
        {
            booking.Status = newStatus;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        Tutor = await _db.Tutors
            .Include(t => t.TutorSubjects)
            .FirstOrDefaultAsync(t => t.UserId == userId);
        if (Tutor == null) return;

        Bookings = await _bookingService.GetByTutorIdAsync(Tutor.Id);
        Reviews = await _reviewService.GetByTutorIdAsync(Tutor.Id);
    }
}
