using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/rooms")]
[Produces("application/json")]
public class RoomsController : ControllerBase
{
    private readonly IReferenceDataService _referenceService;

    public RoomsController(IReferenceDataService referenceService)
    {
        _referenceService = referenceService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetRooms(CancellationToken cancellationToken)
    {
        var rooms = await _referenceService.GetRoomsAsync(cancellationToken);
        return Ok(rooms);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> CreateRoom([FromBody] RoomDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.CreateRoomAsync(request.Number, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NUMBER" ? 409 : 400, new { message = result.Message });

        return CreatedAtAction(nameof(GetRooms), new { id = ((RoomEntity)result.Data!).Id }, result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateRoom(Guid id, [FromBody] RoomDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.UpdateRoomAsync(id, request.Number, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NUMBER" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteRoom(Guid id, CancellationToken cancellationToken)
    {
        var result = await _referenceService.DeleteRoomAsync(id, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "HAS_REFERENCES" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }
}
