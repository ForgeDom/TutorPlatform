using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Models;

namespace TutorPlatform.Features.Reviews.Services;

public class ReviewService
{
    private readonly ApplicationDbContext _db;
    public ReviewService(ApplicationDbContext db) => _db = db;

    private IQueryable<Review> WithIncludes() =>
        _db.Reviews.Include(r => r.Tutor).Include(r => r.Student);

    public async Task<List<Review>> GetAllAsync() =>
        await WithIncludes().OrderByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<List<Review>> GetByTutorIdAsync(int tutorId) =>
        await WithIncludes().Where(r => r.TutorId == tutorId)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<List<Review>> GetByStudentIdAsync(int studentId) =>
        await WithIncludes().Where(r => r.StudentId == studentId)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<Review?> GetByIdAsync(int id) =>
        await WithIncludes().FirstOrDefaultAsync(r => r.Id == id);

    public async Task CreateAsync(Review review)
    {
        review.CreatedAt = DateTime.UtcNow;
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Review review)
    {
        var existing = await _db.Reviews.FindAsync(review.Id);
        if (existing == null) return;
        existing.TutorId = review.TutorId;
        existing.StudentId = review.StudentId;
        existing.Rating = review.Rating;
        existing.Comment = review.Comment;
        existing.IsApproved = review.IsApproved;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return;
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
    }
}
