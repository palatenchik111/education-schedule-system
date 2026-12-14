using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/groups")]
[Produces("application/json")]
public class GroupsController : ControllerBase
{
    private readonly IReferenceDataService _referenceService;

    public GroupsController(IReferenceDataService referenceService)
    {
        _referenceService = referenceService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetGroups(CancellationToken cancellationToken)
    {
        var groups = await _referenceService.GetGroupsAsync(cancellationToken);
        return Ok(groups);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> CreateGroup([FromBody] GroupDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.CreateGroupAsync(request.Name, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NAME" ? 409 : 400, new { message = result.Message });

        return CreatedAtAction(nameof(GetGroups), new { id = ((GroupEntity)result.Data!).Id }, result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateGroup(Guid id, [FromBody] GroupDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.UpdateGroupAsync(id, request.Name, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NAME" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteGroup(Guid id, CancellationToken cancellationToken)
    {
        var result = await _referenceService.DeleteGroupAsync(id, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "HAS_REFERENCES" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }
}
