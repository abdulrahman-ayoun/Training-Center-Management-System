using Microsoft.EntityFrameworkCore;
using TrainingCenter.Api.Data;
using TrainingCenter.Api.Models;
using TrainingCenter.Api.DTOs.Enrollments;

namespace TrainingCenter.Api.Services;

public class EnrollmentService(TrainingCenterDbContext db)
{
    public async Task<(EnrollmentResponseDto? Data, int Code, string Message)> Create(CreateEnrollmentDto input)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        // Serialize seat checks for the same course.
        var course = await db.Courses.FromSqlInterpolated(
            $"SELECT * FROM \"Courses\" WHERE \"Id\" = {input.CourseId} FOR UPDATE").SingleOrDefaultAsync();
        if (course == null) return (null, 404, "Course not found.");
        if (!await db.Students.AnyAsync(s => s.Id == input.StudentId))
            return (null, 404, "Student not found.");
        var active = db.Enrollments.Where(e => e.CourseId == input.CourseId && e.Status == EnrollmentStatus.Active);
        if (await active.AnyAsync(e => e.StudentId == input.StudentId))
            return (null, 409, "Student already enrolled.");
        if (await active.CountAsync() >= course.Capacity)
            return (null, 409, "Course is full.");

        var e = new Enrollment {
            CourseId = input.CourseId, StudentId = input.StudentId,
            Status = EnrollmentStatus.Active, EnrollmentDate = DateTime.UtcNow
        };
        db.Enrollments.Add(e);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return (new(e.Id, e.StudentId, e.CourseId, e.EnrollmentDate, e.Status.ToString()), 201, "");
    }

    public async Task<bool> Cancel(int id)
    {
        var item = await db.Enrollments.FindAsync(id);
        if (item == null || item.Status != EnrollmentStatus.Active) return false;
        item.Status = EnrollmentStatus.Cancelled;
        await db.SaveChangesAsync();
        return true;
    }
}
