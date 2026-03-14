namespace TutorPlatform.Middleware;

public class LoginRequiredMiddleware
{
    private readonly RequestDelegate _next;

    private static readonly string[] PublicPaths =
    {
        "/", "/Index", "/AboutProject",
        "/Features/Users/Login",
        "/Features/Users/Register",
    };

    public LoginRequiredMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "/";

        bool isStatic = path.StartsWith("/css") || path.StartsWith("/js") ||
                        path.StartsWith("/lib") || path.StartsWith("/_") ||
                        path.StartsWith("/favicon");

        bool isPublic = isStatic || PublicPaths.Any(p =>
            path.Equals(p, StringComparison.OrdinalIgnoreCase));

        if (!isPublic && !(context.User.Identity?.IsAuthenticated ?? false))
        {
            context.Response.Redirect("/Features/Users/Login");
            return;
        }

        await _next(context);
    }
}
