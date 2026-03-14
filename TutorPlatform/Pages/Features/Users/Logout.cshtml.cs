using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorPlatform.Features.Users.Services;

namespace TutorPlatform.Pages.Features.Users;

public class LogoutModel : PageModel
{
    private readonly UserService _userService;
    public LogoutModel(UserService userService) => _userService = userService;

    public async Task<IActionResult> OnPostAsync()
    {
        await _userService.LogoutAsync();
        return RedirectToPage("/Index");
    }
}
