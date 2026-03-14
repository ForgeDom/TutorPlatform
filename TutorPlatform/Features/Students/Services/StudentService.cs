using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Models;

namespace TutorPlatform.Features.Students.Services;

public class StudentService
{
    private readonly ApplicationDbContext _db;
    public StudentService(ApplicationDbContext db) => _db = db;

    public async Task<List<Student>> GetAllAsync() =>
        await _db.Students.OrderByDescending(s => s.RegisteredAt).ToListAsync();

    public async Task<Student?> GetByIdAsync(int id) =>
        await _db.Students.FindAsync(id);

    public async Task<Student?> GetByUserIdAsync(string userId) =>
        await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);

    public async Task CreateAsync(Student student)
    {
        student.RegisteredAt = DateTime.UtcNow;
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Student student)
    {
        var existing = await _db.Students.FindAsync(student.Id);
        if (existing == null) return;
        existing.FirstName = student.FirstName;
        existing.LastName = student.LastName;
        existing.Email = student.Email;
        existing.Phone = student.Phone;
        existing.Age = student.Age;
        existing.EducationLevel = student.EducationLevel;
        existing.IsActive = student.IsActive;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null) return;
        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
    }
}
