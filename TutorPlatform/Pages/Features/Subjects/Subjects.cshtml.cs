using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorPlatform.Features.Subjects.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Subjects;

public class SubjectsModel : PageModel
{
    private readonly SubjectService _subjectService;
    public SubjectsModel(SubjectService subjectService) => _subjectService = subjectService;
    public List<Subject> Subjects { get; set; } = new();
    public async Task OnGetAsync() => Subjects = await _subjectService.GetAllAsync();
}
