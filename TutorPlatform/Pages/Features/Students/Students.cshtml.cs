using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorPlatform.Features.Students.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Students;

public class StudentsModel : PageModel
{
    private readonly StudentService _studentService;
    public StudentsModel(StudentService studentService) => _studentService = studentService;
    public List<Student> Students { get; set; } = new();
    public async Task OnGetAsync() => Students = await _studentService.GetAllAsync();
}
