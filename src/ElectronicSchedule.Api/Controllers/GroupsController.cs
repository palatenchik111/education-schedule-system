using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/groups")]
[Produces("application/json")]
public class GroupsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public GroupsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<GroupDto>), 200)]
    public async Task<IActionResult> GetGroups(CancellationToken cancellationToken)
    {
        var groups = await _db.Groups
            .OrderBy(g => g.Name)
            .Select(g => new GroupDto { Id = g.Id, Name = g.Name })
            .ToListAsync(cancellationToken);
        return Ok(groups);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(GroupDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> CreateGroup([FromBody] GroupDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название группы обязательно" });

        if (await _db.Groups.AnyAsync(g => g.Name == request.Name, cancellationToken))
            return Conflict(new { message = "Группа с таким названием уже существует" });

        var group = new GroupEntity { Id = Guid.NewGuid(), Name = request.Name.Trim() };
        _db.Groups.Add(group);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetGroups), new { id = group.Id }, new GroupDto { Id = group.Id, Name = group.Name });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> UpdateGroup(Guid id, [FromBody] GroupDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Название группы обязательно" });

        var group = await _db.Groups.FindAsync(new object[] { id }, cancellationToken);
        if (group == null)
            return NotFound(new { message = "Группа не найдена" });

        if (await _db.Groups.AnyAsync(g => g.Name == request.Name && g.Id != id, cancellationToken))
            return Conflict(new { message = "Группа с таким названием уже существует" });

        group.Name = request.Name.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeleteGroup(Guid id, CancellationToken cancellationToken)
    {
        var group = await _db.Groups.FindAsync(new object[] { id }, cancellationToken);
        if (group == null)
            return NotFound(new { message = "Группа не найдена" });

        if (await _db.Lessons.AnyAsync(l => l.GroupId == id, cancellationToken))
            return Conflict(new { message = "Нельзя удалить группу, на которую есть ссылки в занятиях" });

        _db.Groups.Remove(group);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
