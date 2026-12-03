using ElectronicSchedule.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

/// <summary>
/// Управление учебными группами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class GroupsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public GroupsController(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Получить список всех учебных групп
    /// </summary>
    /// <returns>Список групп</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GroupEntity>), 200)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var groups = await _db.Groups
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken);

        return Ok(groups);
    }

    /// <summary>
    /// Получить группу по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор группы (GUID)</param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GroupEntity), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var group = await _db.Groups.FindAsync(new object[] { id }, cancellationToken);

        if (group == null)
            return NotFound(new { message = "Группа не найдена" });

        return Ok(group);
    }

    /// <summary>
    /// Создать новую учебную группу
    /// </summary>
    /// <param name="request">Данные группы</param>
    [HttpPost]
    [ProducesResponseType(typeof(GroupEntity), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateGroupRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название группы не может быть пустым" });

        var group = new GroupEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim()
        };

        _db.Groups.Add(group);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
    }

    /// <summary>
    /// Обновить данные группы
    /// </summary>
    /// <param name="id">Идентификатор группы</param>
    /// <param name="request">Новые данные</param>
    [HttpPut("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = await _db.Groups.FindAsync(new object[] { id }, cancellationToken);

        if (group == null)
            return NotFound(new { message = "Группа не найдена" });

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название группы не может быть пустым" });

        group.Name = request.Name.Trim();
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Удалить учебную группу
    /// </summary>
    /// <param name="id">Идентификатор группы</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var group = await _db.Groups.FindAsync(new object[] { id }, cancellationToken);

        if (group == null)
            return NotFound(new { message = "Группа не найдена" });

        // Проверяем, есть ли занятия с этой группой
        var hasLessons = await _db.Lessons.AnyAsync(l => l.GroupId == id, cancellationToken);
        if (hasLessons)
            return Conflict(new { message = "Невозможно удалить группу: существуют связанные занятия" });

        _db.Groups.Remove(group);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}

// DTO для создания
public record CreateGroupRequest(string Name);

// DTO для обновления
public record UpdateGroupRequest(string Name);
