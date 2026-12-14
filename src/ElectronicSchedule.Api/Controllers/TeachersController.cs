using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/teachers")]
[Produces("application/json")]
public class TeachersController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TeachersController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<TeacherDto>), 200)]
    public async Task<IActionResult> GetTeachers(CancellationToken cancellationToken)
    {
        var teachers = await _db.Teachers
            .OrderBy(t => t.FullName)
            .Select(t => new TeacherDto { Id = t.Id, FullName = t.FullName })
            .ToListAsync(cancellationToken);
        return Ok(teachers);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(TeacherDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateTeacher([FromBody] TeacherDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest(new { message = "ФИО преподавателя обязательно" });

        var teacher = new TeacherEntity { Id = Guid.NewGuid(), FullName = request.FullName.Trim() };
        _db.Teachers.Add(teacher);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetTeachers), new { id = teacher.Id }, new TeacherDto { Id = teacher.Id, FullName = teacher.FullName });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateTeacher(Guid id, [FromBody] TeacherDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest(new { message = "ФИО преподавателя обязательно" });

        var teacher = await _db.Teachers.FindAsync(new object[] { id }, cancellationToken);
        if (teacher == null)
            return NotFound(new { message = "Преподаватель не найден" });

        teacher.FullName = request.FullName.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeleteTeacher(Guid id, CancellationToken cancellationToken)
    {
        var teacher = await _db.Teachers.FindAsync(new object[] { id }, cancellationToken);
        if (teacher == null)
            return NotFound(new { message = "Преподаватель не найден" });

        if (await _db.Lessons.AnyAsync(l => l.TeacherId == id, cancellationToken))
            return Conflict(new { message = "Нельзя удалить преподавателя, на которого есть ссылки в занятиях" });

        _db.Teachers.Remove(teacher);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
