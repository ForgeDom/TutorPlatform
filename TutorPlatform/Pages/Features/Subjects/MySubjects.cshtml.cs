using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TutorPlatform.Data;
using TutorPlatform.Features.Subjects.Services;
using TutorPlatform.Features.Tutors.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Subjects;

public class MySubjectsModel : PageModel
{
    private readonly TutorService _tutorService;
    private readonly SubjectService _subjectService;
    private readonly ApplicationDbContext _db;

    public MySubjectsModel(TutorService tutorService, SubjectService subjectService, ApplicationDbContext db)
    {
        _tutorService = tutorService;
        _subjectService = subjectService;
        _db = db;
    }

    public List<TutorSubject> MySubjects { get; set; } = new();
    public SelectList AvailableSubjects { get; set; } = null!;
    public int CurrentTutorId { get; set; }

    [BindProperty]
    public TutorSubject NewTutorSubject { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        _db.TutorSubjects.Add(NewTutorSubject);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Предмет додано!";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var ts = await _db.TutorSubjects.FindAsync(id);
        if (ts != null)
        {
            _db.TutorSubjects.Remove(ts);
            await _db.SaveChangesAsync();
        }
        TempData["Success"] = "Предмет видалено.";
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var tutor = await _tutorService.GetByUserIdAsync(userId);
        if (tutor == null) return;

        CurrentTutorId = tutor.Id;

        MySubjects = await _db.TutorSubjects
            .Include(ts => ts.Subject)
            .Where(ts => ts.TutorId == tutor.Id)
            .ToListAsync();

        AvailableSubjects = new SelectList(await _subjectService.GetAllAsync(), "Id", "Name");
    }
}
