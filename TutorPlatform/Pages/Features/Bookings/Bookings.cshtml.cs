using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorPlatform.Features.Bookings.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Bookings;

public class BookingsModel : PageModel
{
    private readonly BookingService _bookingService;
    public BookingsModel(BookingService bookingService) => _bookingService = bookingService;
    public List<Booking> Bookings { get; set; } = new();
    public async Task OnGetAsync() => Bookings = await _bookingService.GetAllAsync();
}
