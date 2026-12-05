using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TeachersController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public TeachersController(ApplicationDbContext db) { _db = db; }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TeacherEntity>), 200)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _db.Teachers.OrderBy(t => t.FullName).ToListAsync(cancellationToken));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TeacherEntity), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var teacher = await _db.Teachers.FindAsync(new object[] { id }, cancellationToken);
        return teacher == null ? NotFound(new { message = "Преподаватель не найден" }) : Ok(teacher);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TeacherEntity), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateTeacherRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName)) return BadRequest(new { message = "ФИО не может быть пустым" });
        var teacher = new TeacherEntity { Id = Guid.NewGuid(), FullName = request.FullName.Trim() };
        _db.Teachers.Add(teacher);
        await _db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = teacher.Id }, teacher);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTeacherRequest request, CancellationToken cancellationToken)
    {
        var teacher = await _db.Teachers.FindAsync(new object[] { id }, cancellationToken);
        if (teacher == null) return NotFound(new { message = "Преподаватель не найден" });
        if (string.IsNullOrWhiteSpace(request.FullName)) return BadRequest(new { message = "ФИО не может быть пустым" });
        teacher.FullName = request.FullName.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var teacher = await _db.Teachers.FindAsync(new object[] { id }, cancellationToken);
        if (teacher == null) return NotFound(new { message = "Преподаватель не найден" });
        if (await _db.Lessons.AnyAsync(l => l.TeacherId == id, cancellationToken))
            return Conflict(new { message = "Невозможно удалить преподавателя: существуют связанные занятия" });
        _db.Teachers.Remove(teacher);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
public record CreateTeacherRequest(string FullName);
public record UpdateTeacherRequest(string FullName);
