using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorPlatform.Features.Users.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Users;

public class ManageModel : PageModel
{
    private readonly UserService _userService;
    public ManageModel(UserService userService) => _userService = userService;
    public List<AppUser> Users { get; set; } = new();
    public async Task OnGetAsync() => Users = await _userService.GetAllAsync();
}
