using System.ComponentModel.DataAnnotations;

namespace TrainingCenter.Api.DTOs.Courses;

public class CreateCourseDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    [Required]
    public DateOnly? StartDate { get; set; }
    [Required]
    public DateOnly? EndDate { get; set; }
    [Range(1, int.MaxValue)]
    public int? InstructorId { get; set; }
}

public class UpdateCourseDto : CreateCourseDto { }

public class AssignInstructorDto
{
    [Required, Range(1, int.MaxValue)]
    public int? InstructorId { get; set; }
}
