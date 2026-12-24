using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingCenter.Api.Data;
using TrainingCenter.Api.DTOs.Instructors;
using TrainingCenter.Api.Models;

namespace TrainingCenter.Api.Controllers;

[ApiController]
[Route("api/instructors")]
public class InstructorsController(TrainingCenterDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<InstructorResponseDto>> GetAll()
    {
        var query = db.Instructors.AsNoTracking();
        return await query.OrderBy(x => x.Name)
            .Select(x => new InstructorResponseDto(x.Id, x.Name, x.Email, x.Specialization))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await db.Instructors.FindAsync(id);
        if (x == null) return NotFound();
        return Ok(new InstructorResponseDto(x.Id, x.Name, x.Email, x.Specialization));
    }

    private static void Apply(Instructor x, CreateInstructorDto dto)
    {
        x.Name = dto.Name.Trim();
        x.Email = dto.Email.Trim();
        x.Specialization = dto.Specialization.Trim();
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateInstructorDto dto)
    {
        var x = new Instructor();
        Apply(x, dto);
        db.Instructors.Add(x);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = x.Id }, new { x.Id });
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateInstructorDto dto)
    {
        var x = await db.Instructors.FindAsync(id);
        if (x == null) return NotFound();
        Apply(x, dto);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Instructors.FindAsync(id);
        if (x == null) return NotFound();
        if (await db.Courses.AnyAsync(e => e.InstructorId == id))
            return Conflict(new { message = "Cannot delete an instructor linked to courses." });
        db.Instructors.Remove(x);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
