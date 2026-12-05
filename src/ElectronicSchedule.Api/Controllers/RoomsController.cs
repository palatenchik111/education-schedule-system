using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RoomsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public RoomsController(ApplicationDbContext db) { _db = db; }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RoomEntity>), 200)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _db.Rooms.OrderBy(r => r.Number).ToListAsync(cancellationToken));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RoomEntity), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var room = await _db.Rooms.FindAsync(new object[] { id }, cancellationToken);
        return room == null ? NotFound(new { message = "Аудитория не найдена" }) : Ok(room);
    }

    [HttpPost]
    [ProducesResponseType(typeof(RoomEntity), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateRoomRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Number)) return BadRequest(new { message = "Номер аудитории не может быть пустым" });
        var room = new RoomEntity { Id = Guid.NewGuid(), Number = request.Number.Trim() };
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = await _db.Rooms.FindAsync(new object[] { id }, cancellationToken);
        if (room == null) return NotFound(new { message = "Аудитория не найдена" });
        if (string.IsNullOrWhiteSpace(request.Number)) return BadRequest(new { message = "Номер не может быть пустым" });
        room.Number = request.Number.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var room = await _db.Rooms.FindAsync(new object[] { id }, cancellationToken);
        if (room == null) return NotFound(new { message = "Аудитория не найдена" });
        if (await _db.Lessons.AnyAsync(l => l.RoomId == id, cancellationToken))
            return Conflict(new { message = "Невозможно удалить аудиторию: существуют связанные занятия" });
        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
public record CreateRoomRequest(string Number);
public record UpdateRoomRequest(string Number);
