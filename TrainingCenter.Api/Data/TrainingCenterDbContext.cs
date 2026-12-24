using Microsoft.EntityFrameworkCore;
using TrainingCenter.Api.Models;

namespace TrainingCenter.Api.Data;

public class TrainingCenterDbContext(DbContextOptions<TrainingCenterDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(u => u.Email).IsUnique();
        model.Entity<Student>().ToTable(t =>
            t.HasCheckConstraint("CK_Age", "\"Age\" BETWEEN 16 AND 100"));
        model.Entity<Course>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Capacity", "\"Capacity\" > 0");
            t.HasCheckConstraint("CK_Dates", "\"EndDate\" > \"StartDate\"");
        });
        model.Entity<Course>().HasOne<Instructor>().WithMany()
            .HasForeignKey(c => c.InstructorId).OnDelete(DeleteBehavior.Restrict);

        var enrollment = model.Entity<Enrollment>();
        enrollment.HasOne<Student>().WithMany().HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        enrollment.HasOne<Course>().WithMany().HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
        enrollment.Property(e => e.Status).HasConversion<string>();
        enrollment.HasIndex(e => new { e.StudentId, e.CourseId })
            .IsUnique().HasFilter("\"Status\" = 'Active'");
    }
}
