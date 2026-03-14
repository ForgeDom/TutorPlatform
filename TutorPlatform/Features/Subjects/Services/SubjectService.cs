using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Models;

namespace TutorPlatform.Features.Subjects.Services;

public class SubjectService
{
    private readonly ApplicationDbContext _db;
    public SubjectService(ApplicationDbContext db) => _db = db;

    public async Task<List<Subject>> GetAllAsync() =>
        await _db.Subjects.OrderBy(s => s.Name).ToListAsync();

    public async Task<Subject?> GetByIdAsync(int id) =>
        await _db.Subjects.FindAsync(id);

    public async Task CreateAsync(Subject subject)
    {
        _db.Subjects.Add(subject);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Subject subject)
    {
        var existing = await _db.Subjects.FindAsync(subject.Id);
        if (existing == null) return;
        existing.Name = subject.Name;
        existing.Category = subject.Category;
        existing.Description = subject.Description;
        existing.IsActive = subject.IsActive;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var subject = await _db.Subjects.FindAsync(id);
        if (subject == null) return;
        _db.Subjects.Remove(subject);
        await _db.SaveChangesAsync();
    }
}
