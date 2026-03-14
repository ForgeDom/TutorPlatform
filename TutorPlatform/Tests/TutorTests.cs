using Microsoft.EntityFrameworkCore;
using TutorPlatform.Data;
using TutorPlatform.Features.Tutors.Services;
using TutorPlatform.Models;
using Xunit;

namespace TutorPlatform.Tests;

public class TutorTests
{
    private ApplicationDbContext CreateDb() =>
        new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

    [Fact]
    public async Task Create_ShouldAddTutor()
    {
        using var db = CreateDb();
        var service = new TutorService(db);
        await service.CreateAsync(new Tutor { FirstName = "Олена", LastName = "Коваль", Email = "o@t.com", HourlyRate = 300m, ExperienceYears = 5 });
        Assert.Equal(1, await db.Tutors.CountAsync());
    }

    [Fact]
    public async Task Read_ShouldReturnCorrectTutor()
    {
        using var db = CreateDb();
        var service = new TutorService(db);
        await service.CreateAsync(new Tutor { FirstName = "Іван", LastName = "Петренко", Email = "i@t.com", HourlyRate = 250m, ExperienceYears = 3 });
        var tutor = (await service.GetAllAsync()).First();
        Assert.Equal("Іван", tutor.FirstName);
        Assert.Equal(250m, tutor.HourlyRate);
    }

    [Fact]
    public async Task Update_ShouldModifyTutor()
    {
        using var db = CreateDb();
        var service = new TutorService(db);
        await service.CreateAsync(new Tutor { FirstName = "Тарас", LastName = "Шевченко", Email = "t@t.com", HourlyRate = 200m, ExperienceYears = 2 });
        var tutor = (await service.GetAllAsync()).First();
        tutor.HourlyRate = 500m;
        await service.UpdateAsync(tutor);
        Assert.Equal(500m, (await service.GetByIdAsync(tutor.Id))!.HourlyRate);
    }

    [Fact]
    public async Task Delete_ShouldRemoveTutor()
    {
        using var db = CreateDb();
        var service = new TutorService(db);
        await service.CreateAsync(new Tutor { FirstName = "А", LastName = "Б", Email = "a@t.com", HourlyRate = 100m, ExperienceYears = 1 });
        var tutor = (await service.GetAllAsync()).First();
        await service.DeleteAsync(tutor.Id);
        Assert.Equal(0, await db.Tutors.CountAsync());
    }

    [Fact]
    public async Task GetAll_ShouldReturnAll()
    {
        using var db = CreateDb();
        var service = new TutorService(db);
        await service.CreateAsync(new Tutor { FirstName = "А", LastName = "А", Email = "a@t.com", HourlyRate = 100m, ExperienceYears = 1 });
        await service.CreateAsync(new Tutor { FirstName = "Б", LastName = "Б", Email = "b@t.com", HourlyRate = 200m, ExperienceYears = 2 });
        Assert.Equal(2, (await service.GetAllAsync()).Count);
    }

    [Fact]
    public void ToString_ShouldContainNameAndRate()
    {
        var tutor = new Tutor { FirstName = "Наталія", LastName = "Павленко", Email = "n@t.com", HourlyRate = 400m, ExperienceYears = 10 };
        var s = tutor.ToString();
        Assert.Contains("Наталія", s);
        Assert.Contains("400", s);
    }

    [Fact]
    public void Annotations_HourlyRateRange_ShouldValidate()
    {
        var tutor = new Tutor { FirstName = "Т", LastName = "Т", Email = "t@t.com", HourlyRate = -1m, ExperienceYears = 1 };
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        var ctx = new System.ComponentModel.DataAnnotations.ValidationContext(tutor);
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(tutor, ctx, results, true);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Tutor.HourlyRate)));
    }

    [Fact]
    public void Annotations_RequiredFields_ShouldFail()
    {
        var tutor = new Tutor { FirstName = null!, LastName = null!, Email = null! };
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        var ctx = new System.ComponentModel.DataAnnotations.ValidationContext(tutor);
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(tutor, ctx, results, true);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Tutor.FirstName)));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Tutor.Email)));
    }
}
