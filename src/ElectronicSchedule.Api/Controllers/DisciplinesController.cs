using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/disciplines")]
[Produces("application/json")]
public class DisciplinesController : ControllerBase
{
    private readonly IReferenceDataService _referenceService;

    public DisciplinesController(IReferenceDataService referenceService)
    {
        _referenceService = referenceService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetDisciplines(CancellationToken cancellationToken)
    {
        var disciplines = await _referenceService.GetDisciplinesAsync(cancellationToken);
        return Ok(disciplines);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> CreateDiscipline([FromBody] DisciplineDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.CreateDisciplineAsync(request.Name, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NAME" ? 409 : 400, new { message = result.Message });

        return CreatedAtAction(nameof(GetDisciplines), new { id = ((DisciplineEntity)result.Data!).Id }, result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateDiscipline(Guid id, [FromBody] DisciplineDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.UpdateDisciplineAsync(id, request.Name, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NAME" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteDiscipline(Guid id, CancellationToken cancellationToken)
    {
        var result = await _referenceService.DeleteDisciplineAsync(id, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "HAS_REFERENCES" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }
}
