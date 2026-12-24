using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingCenter.Api.Data;
using TrainingCenter.Api.DTOs.Students;
using TrainingCenter.Api.Models;

namespace TrainingCenter.Api.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController(TrainingCenterDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<StudentResponseDto>> GetAll([FromQuery] string? name, [FromQuery] string? major)
    {
        var query = db.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.Name.ToLower().Contains(name.Trim().ToLower()));
        if (!string.IsNullOrWhiteSpace(major))
            query = query.Where(x => x.Major.ToLower() == major.Trim().ToLower());

        return await query.OrderBy(x => x.Name)
            .Select(x => new StudentResponseDto(x.Id, x.Name, x.Email, x.Age, x.Major, x.Phone))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await db.Students.FindAsync(id);
        if (x == null) return NotFound();
        return Ok(new StudentResponseDto(x.Id, x.Name, x.Email, x.Age, x.Major, x.Phone));
    }

    private static void Apply(Student x, CreateStudentDto dto)
    {
        x.Name = dto.Name.Trim();
        x.Email = dto.Email.Trim();
        x.Age = dto.Age;
        x.Major = dto.Major.Trim();
        x.Phone = dto.Phone.Trim();
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentDto dto)
    {
        var x = new Student();
        Apply(x, dto);
        db.Students.Add(x);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = x.Id }, new { x.Id });
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        var x = await db.Students.FindAsync(id);
        if (x == null) return NotFound();
        Apply(x, dto);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Students.FindAsync(id);
        if (x == null) return NotFound();
        if (await db.Enrollments.AnyAsync(e => e.StudentId == id))
            return Conflict(new { message = "Cannot delete a student linked to enrollments." });
        db.Students.Remove(x);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
