using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Models;

namespace TutorPlatform.Features.Bookings.Services;

public class BookingService
{
    private readonly ApplicationDbContext _db;
    public BookingService(ApplicationDbContext db) => _db = db;

    private IQueryable<Booking> WithIncludes() =>
        _db.Bookings.Include(b => b.Tutor).Include(b => b.Student).Include(b => b.Subject);

    public async Task<List<Booking>> GetAllAsync() =>
        await WithIncludes().OrderByDescending(b => b.SessionDate).ToListAsync();

    public async Task<List<Booking>> GetByStudentIdAsync(int studentId) =>
        await WithIncludes().Where(b => b.StudentId == studentId)
            .OrderByDescending(b => b.SessionDate).ToListAsync();

    public async Task<List<Booking>> GetByTutorIdAsync(int tutorId) =>
        await WithIncludes().Where(b => b.TutorId == tutorId)
            .OrderByDescending(b => b.SessionDate).ToListAsync();

    public async Task<Booking?> GetByIdAsync(int id) =>
        await WithIncludes().FirstOrDefaultAsync(b => b.Id == id);

    public async Task CreateAsync(Booking booking)
    {
        booking.SessionDate = DateTime.SpecifyKind(booking.SessionDate, DateTimeKind.Utc); 
        booking.Notes = booking.Notes ?? string.Empty;
        booking.CreatedAt = DateTime.UtcNow;
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        var existing = await _db.Bookings.FindAsync(booking.Id);
        if (existing == null) return;
        existing.TutorId = booking.TutorId;
        existing.StudentId = booking.StudentId;
        existing.SubjectId = booking.SubjectId;
        existing.SessionDate = booking.SessionDate;
        existing.DurationMinutes = booking.DurationMinutes;
        existing.TotalPrice = booking.TotalPrice;
        existing.Status = booking.Status;
        existing.Notes = booking.Notes;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking == null) return;
        _db.Bookings.Remove(booking);
        await _db.SaveChangesAsync();
    }
}
