using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/disciplines")]
[Produces("application/json")]
public class DisciplinesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public DisciplinesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<DisciplineDto>), 200)]
    public async Task<IActionResult> GetDisciplines(CancellationToken cancellationToken)
    {
        var disciplines = await _db.Disciplines
            .OrderBy(d => d.Name)
            .Select(d => new DisciplineDto { Id = d.Id, Name = d.Name })
            .ToListAsync(cancellationToken);
        return Ok(disciplines);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(DisciplineDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> CreateDiscipline([FromBody] DisciplineDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название дисциплины обязательно" });

        if (await _db.Disciplines.AnyAsync(d => d.Name == request.Name, cancellationToken))
            return Conflict(new { message = "Дисциплина с таким названием уже существует" });

        var discipline = new DisciplineEntity { Id = Guid.NewGuid(), Name = request.Name.Trim() };
        _db.Disciplines.Add(discipline);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetDisciplines), new { id = discipline.Id }, new DisciplineDto { Id = discipline.Id, Name = discipline.Name });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> UpdateDiscipline(Guid id, [FromBody] DisciplineDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название дисциплины обязательно" });

        var discipline = await _db.Disciplines.FindAsync(new object[] { id }, cancellationToken);
        if (discipline == null)
            return NotFound(new { message = "Дисциплина не найдена" });

        if (await _db.Disciplines.AnyAsync(d => d.Name == request.Name && d.Id != id, cancellationToken))
            return Conflict(new { message = "Дисциплина с таким названием уже существует" });

        discipline.Name = request.Name.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeleteDiscipline(Guid id, CancellationToken cancellationToken)
    {
        var discipline = await _db.Disciplines.FindAsync(new object[] { id }, cancellationToken);
        if (discipline == null)
            return NotFound(new { message = "Дисциплина не найдена" });

        if (await _db.Lessons.AnyAsync(l => l.DisciplineId == id, cancellationToken))
            return Conflict(new { message = "Нельзя удалить дисциплину, на которую есть ссылки в занятиях" });

        _db.Disciplines.Remove(discipline);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
