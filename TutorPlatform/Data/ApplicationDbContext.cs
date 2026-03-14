using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TutorPlatform.Models;

namespace TutorPlatform.Data;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Tutor> Tutors => Set<Tutor>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<TutorSubject> TutorSubjects => Set<TutorSubject>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Tutor>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.HourlyRate).HasColumnType("decimal(10,2)");
            e.Property(t => t.FirstName).IsRequired().HasMaxLength(100);
            e.Property(t => t.LastName).IsRequired().HasMaxLength(100);
            e.Property(t => t.Email).IsRequired().HasMaxLength(200);
        });

        builder.Entity<Student>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.FirstName).IsRequired().HasMaxLength(100);
            e.Property(s => s.LastName).IsRequired().HasMaxLength(100);
            e.Property(s => s.Email).IsRequired().HasMaxLength(200);
        });

        // AppUser додаткові поля — явно вказуємо defaults щоб не було NULL помилок
        builder.Entity<AppUser>(e =>
        {
            e.Property(u => u.FirstName).IsRequired().HasMaxLength(100).HasDefaultValue("");
            e.Property(u => u.LastName).IsRequired().HasMaxLength(100).HasDefaultValue("");
            e.Property(u => u.Role).IsRequired().HasMaxLength(20).HasDefaultValue("Student");
        });

        builder.Entity<Subject>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Name).IsRequired().HasMaxLength(100);
        });

        builder.Entity<TutorSubject>(e =>
        {
            e.HasKey(ts => ts.Id);
            e.Property(ts => ts.CustomRate).HasColumnType("decimal(10,2)");
            e.HasOne(ts => ts.Tutor)
                .WithMany(t => t.TutorSubjects)
                .HasForeignKey(ts => ts.TutorId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ts => ts.Subject)
                .WithMany(s => s.TutorSubjects)
                .HasForeignKey(ts => ts.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Booking>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.TotalPrice).HasColumnType("decimal(10,2)");
            e.HasOne(b => b.Tutor)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TutorId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Student)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Subject)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Review>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasOne(r => r.Tutor)
                .WithMany(t => t.Reviews)
                .HasForeignKey(r => r.TutorId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Student)
                .WithMany(s => s.Reviews)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Subject>().HasData(
            new Subject { Id = 1, Name = "Математика", Description = "Алгебра, геометрія, математичний аналіз", Category = "Точні науки" },
            new Subject { Id = 2, Name = "Англійська мова", Description = "Граматика, розмовна практика, підготовка до ЗНО", Category = "Мови" },
            new Subject { Id = 3, Name = "Фізика", Description = "Механіка, електродинаміка, оптика", Category = "Точні науки" },
            new Subject { Id = 4, Name = "Хімія", Description = "Органічна та неорганічна хімія", Category = "Природничі науки" },
            new Subject { Id = 5, Name = "Програмування", Description = "C#, Python, JavaScript, алгоритми", Category = "IT" }
        );
    }
}
