using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/rooms")]
[Produces("application/json")]
public class RoomsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public RoomsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<RoomDto>), 200)]
    public async Task<IActionResult> GetRooms(CancellationToken cancellationToken)
    {
        var rooms = await _db.Rooms
            .OrderBy(r => r.Number)
            .Select(r => new RoomDto { Id = r.Id, Number = r.Number })
            .ToListAsync(cancellationToken);
        return Ok(rooms);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(RoomDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> CreateRoom([FromBody] RoomDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Number))
            return BadRequest(new { message = "Номер аудитории обязателен" });

        if (await _db.Rooms.AnyAsync(r => r.Number == request.Number, cancellationToken))
            return Conflict(new { message = "Аудитория с таким номером уже существует" });

        var room = new RoomEntity { Id = Guid.NewGuid(), Number = request.Number.Trim() };
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetRooms), new { id = room.Id }, new RoomDto { Id = room.Id, Number = room.Number });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> UpdateRoom(Guid id, [FromBody] RoomDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Number))
            return BadRequest(new { message = "Номер аудитории обязателен" });

        var room = await _db.Rooms.FindAsync(new object[] { id }, cancellationToken);
        if (room == null)
            return NotFound(new { message = "Аудитория не найдена" });

        if (await _db.Rooms.AnyAsync(r => r.Number == request.Number && r.Id != id, cancellationToken))
            return Conflict(new { message = "Аудитория с таким номером уже существует" });

        room.Number = request.Number.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> DeleteRoom(Guid id, CancellationToken cancellationToken)
    {
        var room = await _db.Rooms.FindAsync(new object[] { id }, cancellationToken);
        if (room == null)
            return NotFound(new { message = "Аудитория не найдена" });

        if (await _db.Lessons.AnyAsync(l => l.RoomId == id, cancellationToken))
            return Conflict(new { message = "Нельзя удалить аудиторию, на которую есть ссылки в занятиях" });

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
