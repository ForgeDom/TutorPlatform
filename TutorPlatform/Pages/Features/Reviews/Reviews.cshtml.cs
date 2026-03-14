using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TutorPlatform.Features.Reviews.Services;
using TutorPlatform.Models;

namespace TutorPlatform.Pages.Features.Reviews;

public class ReviewsModel : PageModel
{
    private readonly ReviewService _reviewService;
    public ReviewsModel(ReviewService reviewService) => _reviewService = reviewService;
    public List<Review> Reviews { get; set; } = new();

    public async Task OnGetAsync() => Reviews = await _reviewService.GetAllAsync();

    public async Task<IActionResult> OnPostApproveAsync(int id)
    {
        var review = await _reviewService.GetByIdAsync(id);
        if (review != null)
        {
            review.IsApproved = true;
            await _reviewService.UpdateAsync(review);
        }
        return RedirectToPage();
    }
}
