using ElectronicSchedule.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

/// <summary>
/// Управление дисциплинами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DisciplinesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public DisciplinesController(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Получить список всех дисциплин
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DisciplineEntity>), 200)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var disciplines = await _db.Disciplines
            .OrderBy(d => d.Name)
            .ToListAsync(cancellationToken);

        return Ok(disciplines);
    }

    /// <summary>
    /// Получить дисциплину по идентификатору
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DisciplineEntity), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var discipline = await _db.Disciplines.FindAsync(new object[] { id }, cancellationToken);

        if (discipline == null)
            return NotFound(new { message = "Дисциплина не найдена" });

        return Ok(discipline);
    }

    /// <summary>
    /// Создать новую дисциплину
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(DisciplineEntity), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateDisciplineRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название дисциплины не может быть пустым" });

        var discipline = new DisciplineEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim()
        };

        _db.Disciplines.Add(discipline);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = discipline.Id }, discipline);
    }

    /// <summary>
    /// Обновить данные дисциплины
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDisciplineRequest request, CancellationToken cancellationToken)
    {
        var discipline = await _db.Disciplines.FindAsync(new object[] { id }, cancellationToken);

        if (discipline == null)
            return NotFound(new { message = "Дисциплина не найдена" });

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название дисциплины не может быть пустым" });

        discipline.Name = request.Name.Trim();
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Удалить дисциплину
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var discipline = await _db.Disciplines.FindAsync(new object[] { id }, cancellationToken);

        if (discipline == null)
            return NotFound(new { message = "Дисциплина не найдена" });

        var hasLessons = await _db.Lessons.AnyAsync(l => l.DisciplineId == id, cancellationToken);
        if (hasLessons)
            return Conflict(new { message = "Невозможно удалить дисциплину: существуют связанные занятия" });

        _db.Disciplines.Remove(discipline);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}

public record CreateDisciplineRequest(string Name);
public record UpdateDisciplineRequest(string Name);
