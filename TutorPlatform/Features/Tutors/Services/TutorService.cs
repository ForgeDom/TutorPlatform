using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Models;

namespace TutorPlatform.Features.Tutors.Services;

public class TutorService
{
    private readonly ApplicationDbContext _db;
    public TutorService(ApplicationDbContext db) => _db = db;

    public async Task<List<Tutor>> GetAllAsync() =>
        await _db.Tutors.Where(t => t.IsActive).OrderByDescending(t => t.CreatedAt).ToListAsync();

    public async Task<Tutor?> GetByIdAsync(int id) =>
        await _db.Tutors.FindAsync(id);

    public async Task<Tutor?> GetByUserIdAsync(string userId) =>
        await _db.Tutors.FirstOrDefaultAsync(t => t.UserId == userId);

    public async Task CreateAsync(Tutor tutor)
    {
        tutor.CreatedAt = DateTime.UtcNow;
        _db.Tutors.Add(tutor);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tutor tutor)
    {
        var existing = await _db.Tutors.FindAsync(tutor.Id);
        if (existing == null) return;
        existing.FirstName = tutor.FirstName;
        existing.LastName = tutor.LastName;
        existing.Email = tutor.Email;
        existing.Phone = tutor.Phone;
        existing.Bio = tutor.Bio;
        existing.HourlyRate = tutor.HourlyRate;
        existing.ExperienceYears = tutor.ExperienceYears;
        existing.IsActive = tutor.IsActive;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var tutor = await _db.Tutors.FindAsync(id);
        if (tutor == null) return;
        _db.Tutors.Remove(tutor);
        await _db.SaveChangesAsync();
    }
}
