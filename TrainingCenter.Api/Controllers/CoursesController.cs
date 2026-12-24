using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingCenter.Api.Data;
using TrainingCenter.Api.DTOs.Courses;
using TrainingCenter.Api.Models;

namespace TrainingCenter.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(TrainingCenterDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<CourseResponseDto>> GetAll()
    {
        var query = db.Courses.AsNoTracking();
        return await query.OrderBy(x => x.Title)
            .Select(x => new CourseResponseDto(x.Id, x.Title, x.Description, x.Capacity, x.StartDate, x.EndDate, x.InstructorId,
                db.Instructors.Where(i => i.Id == x.InstructorId).Select(i => i.Name).FirstOrDefault()))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await db.Courses.FindAsync(id);
        if (x == null) return NotFound();
        var instructor = x.InstructorId is int teacher ? await db.Instructors.FindAsync(teacher) : null;
        int count = await db.Enrollments.CountAsync(e => e.CourseId == id && e.Status == EnrollmentStatus.Active);
        return Ok(new CourseDetailsDto(x.Id, x.Title, x.Description, x.Capacity, x.StartDate, x.EndDate, x.InstructorId,
            instructor?.Name, instructor?.Email, instructor?.Specialization, count));
    }

    private static void Apply(Course x, CreateCourseDto dto)
    {
        x.Title = dto.Title.Trim();
        x.Description = dto.Description.Trim();
        x.Capacity = dto.Capacity;
        x.StartDate = dto.StartDate.GetValueOrDefault();
        x.EndDate = dto.EndDate.GetValueOrDefault();
        x.InstructorId = dto.InstructorId;
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateCourseDto dto)
    {
        if (dto.EndDate <= dto.StartDate)
            return BadRequest(new { message = "End date must be after start date." });
        if (dto.InstructorId is int teacher && !await db.Instructors.AnyAsync(i => i.Id == teacher))
            return BadRequest(new { message = "Instructor does not exist." });
        var x = new Course();
        Apply(x, dto);
        db.Courses.Add(x);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = x.Id }, new { x.Id });
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCourseDto dto)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var x = await db.Courses.FromSqlInterpolated(
            $"SELECT * FROM \"Courses\" WHERE \"Id\" = {id} FOR UPDATE").SingleOrDefaultAsync();
        if (x == null) return NotFound();
        if (dto.EndDate <= dto.StartDate)
            return BadRequest(new { message = "End date must be after start date." });
        if (dto.InstructorId is int teacher && !await db.Instructors.AnyAsync(i => i.Id == teacher))
            return BadRequest(new { message = "Instructor does not exist." });
        if (dto.Capacity < await db.Enrollments.CountAsync(e => e.CourseId == id && e.Status == EnrollmentStatus.Active))
            return Conflict(new { message = "Capacity is below active enrollment." });
        Apply(x, dto);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return NoContent();
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPut("{id:int}/instructor")]
    public async Task<IActionResult> AssignInstructor(int id, AssignInstructorDto dto)
    {
        var course = await db.Courses.FindAsync(id);
        if (course == null) return NotFound();
        if (!await db.Instructors.AnyAsync(i => i.Id == dto.InstructorId))
            return NotFound(new { message = "Instructor does not exist." });
        course.InstructorId = dto.InstructorId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Courses.FindAsync(id);
        if (x == null) return NotFound();
        if (await db.Enrollments.AnyAsync(e => e.CourseId == id))
            return Conflict(new { message = "Cannot delete a course linked to enrollments." });
        db.Courses.Remove(x);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
