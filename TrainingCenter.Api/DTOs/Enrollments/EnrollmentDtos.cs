using System.ComponentModel.DataAnnotations;
namespace TrainingCenter.Api.DTOs.Enrollments;

public class CreateEnrollmentDto
{
    [Range(1, int.MaxValue)] public int StudentId { get; set; }
    [Range(1, int.MaxValue)] public int CourseId { get; set; }
}
public record EnrollmentResponseDto(int Id, int StudentId, int CourseId, DateTime EnrollmentDate, string Status);
public record StudentCourseDto(int EnrollmentId, int CourseId, string Title);
public record CourseStudentDto(int EnrollmentId, int StudentId, string Name);
