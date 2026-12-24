using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TrainingCenter.Api.Data;
using TrainingCenter.Api.Services;
using TrainingCenter.Api.Models;
using TrainingCenter.Api.DTOs.Enrollments;

namespace TrainingCenter.Api.Controllers;

[ApiController, Route("api/enrollments")]
public class EnrollmentsController(EnrollmentService service, TrainingCenterDbContext db) : ControllerBase
{
    [Authorize, HttpPost]
    public async Task<IActionResult> Create(CreateEnrollmentDto input)
    {
        var result = await service.Create(input);
        if (result.Data == null) return StatusCode(result.Code, new { message = result.Message });
        return StatusCode(201, result.Data);
    }

    [Authorize, HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        if (!await service.Cancel(id)) return NotFound(new { message = "Active enrollment not found." });
        return NoContent();
    }

    [HttpGet("/api/students/{id:int}/courses")]
    public async Task<IActionResult> Courses(int id)
    {
        if (!await db.Students.AnyAsync(s => s.Id == id)) return NotFound();
        return Ok(await (from e in db.Enrollments join c in db.Courses on e.CourseId equals c.Id
            where e.StudentId == id && e.Status == EnrollmentStatus.Active
            orderby c.Title select new StudentCourseDto(e.Id, c.Id, c.Title)).ToListAsync());
    }

    [HttpGet("/api/courses/{id:int}/students")]
    public async Task<IActionResult> Students(int id)
    {
        if (!await db.Courses.AnyAsync(c => c.Id == id)) return NotFound();
        return Ok(await (from e in db.Enrollments join s in db.Students on e.StudentId equals s.Id
            where e.CourseId == id && e.Status == EnrollmentStatus.Active
            orderby s.Name select new CourseStudentDto(e.Id, s.Id, s.Name)).ToListAsync());
    }
}
