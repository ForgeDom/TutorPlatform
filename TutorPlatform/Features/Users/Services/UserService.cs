using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Models;

namespace TutorPlatform.Features.Users.Services;

public class UserService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _db;

    public UserService(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _db = db;
    }

    public async Task<List<AppUser>> GetAllAsync() =>
        await _userManager.Users.OrderBy(u => u.CreatedAt).ToListAsync();

    public async Task<(bool Success, string Error)> RegisterAsync(
        string firstName, string lastName, string email,
        string password, string role,
        decimal hourlyRate = 0, int experienceYears = 0, string bio = "",
        int age = 0, string educationLevel = "Школяр")
    {
        // Нормалізуємо роль — завжди з великої: "Tutor" / "Student" / "Admin"
        var normalizedRole = NormalizeRole(role);

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty,
            Role = normalizedRole,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return (false, string.Join("; ", result.Errors.Select(e => e.Description)));

        // Переконуємось що роль існує
        if (!await _roleManager.RoleExistsAsync(normalizedRole))
            await _roleManager.CreateAsync(new IdentityRole(normalizedRole));

        await _userManager.AddToRoleAsync(user, normalizedRole);
        await _signInManager.SignInAsync(user, isPersistent: false);

        try
        {
            if (normalizedRole == "Tutor")
            {
                _db.Tutors.Add(new Tutor
                {
                    FirstName = firstName ?? string.Empty,
                    LastName = lastName ?? string.Empty,
                    Email = email ?? string.Empty,
                    Phone = string.Empty,
                    Bio = bio ?? string.Empty,
                    HourlyRate = hourlyRate,
                    ExperienceYears = experienceYears,
                    IsActive = true,
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else if (normalizedRole == "Student")
            {
                _db.Students.Add(new Student
                {
                    FirstName = firstName ?? string.Empty,
                    LastName = lastName ?? string.Empty,
                    Email = email ?? string.Empty,
                    Phone = string.Empty,
                    Age = age > 0 ? age : 18,
                    EducationLevel = string.IsNullOrEmpty(educationLevel) ? "Школяр" : educationLevel,
                    IsActive = true,
                    UserId = user.Id,
                    RegisteredAt = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Акаунт створено — профіль можна заповнити пізніше
            Console.WriteLine($"[UserService] Profile creation error: {ex.Message}");
        }

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Role)> LoginAsync(string email, string password)
    {
        var result = await _signInManager.PasswordSignInAsync(
            email, password, isPersistent: false, lockoutOnFailure: false);

        if (!result.Succeeded) return (false, string.Empty);

        var user = await _userManager.FindByEmailAsync(email);
        return (true, user?.Role ?? "Student");
    }

    public async Task LogoutAsync() =>
        await _signInManager.SignOutAsync();

    // Нормалізація ролі з будь-якого регістру -> правильний формат
    private static string NormalizeRole(string? role) =>
        (role ?? string.Empty).ToLower() switch
        {
            "admin"   => "Admin",
            "tutor"   => "Tutor",
            "student" => "Student",
            _         => "Student"
        };
}
