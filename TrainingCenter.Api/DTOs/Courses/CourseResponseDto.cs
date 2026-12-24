namespace TrainingCenter.Api.DTOs.Courses;

public record CourseResponseDto(int Id, string Title, string Description, int Capacity, DateOnly StartDate, DateOnly EndDate, int? InstructorId, string? InstructorName);

public record CourseDetailsDto(int Id, string Title, string Description, int Capacity, DateOnly StartDate, DateOnly EndDate, int? InstructorId, string? InstructorName,
    string? InstructorEmail, string? Specialization, int RegisteredStudentCount);
