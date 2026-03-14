using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorPlatform.Features.Tutors.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Tutors;

public class TutorsModel : PageModel
{
    private readonly TutorService _tutorService;
    public TutorsModel(TutorService tutorService) => _tutorService = tutorService;
    public List<Tutor> Tutors { get; set; } = new();
    public async Task OnGetAsync() => Tutors = await _tutorService.GetAllAsync();
}
