namespace TutorPlatform.Middleware;

public class RoleAccessMiddleware
{
    private readonly RequestDelegate _next;

    // Тільки для admin
    private static readonly string[] AdminOnlyPaths =
    {
        "/Features/Users/Manage",
        "/Features/Tutors/Tutors",
        "/Features/Students/Students",
        "/Features/Subjects/Subjects",
        "/Features/Bookings/Bookings",
        "/Features/Reviews/Reviews",
    };

    // Тільки для tutor
    private static readonly string[] TutorOnlyPaths =
    {
        "/Features/Tutors/TutorDashboard",
        "/Features/Tutors/TutorProfile",
        "/Features/Subjects/MySubjects",
    };

    // Тільки для student
    private static readonly string[] StudentOnlyPaths =
    {
        "/Features/Students/StudentDashboard",
        "/Features/Students/StudentProfile",
        "/Features/Students/FindTutors",
    };

    public RoleAccessMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "/";
        var user = context.User;

        if (!user.Identity?.IsAuthenticated ?? true)
        {
            await _next(context);
            return;
        }

        bool isAdminOnly = AdminOnlyPaths.Any(p =>
            path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

        bool isTutorOnly = TutorOnlyPaths.Any(p =>
            path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

        bool isStudentOnly = StudentOnlyPaths.Any(p =>
            path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

        if (isAdminOnly && !user.IsInRole("Admin"))
        {
            context.Response.Redirect("/Index");
            return;
        }

        if (isTutorOnly && !user.IsInRole("Tutor") && !user.IsInRole("Admin"))
        {
            context.Response.Redirect("/Index");
            return;
        }

        if (isStudentOnly && !user.IsInRole("Student") && !user.IsInRole("Admin"))
        {
            context.Response.Redirect("/Index");
            return;
        }

        await _next(context);
    }
}
