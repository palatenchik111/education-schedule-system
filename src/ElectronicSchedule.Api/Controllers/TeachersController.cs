using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/teachers")]
[Produces("application/json")]
public class TeachersController : ControllerBase
{
    private readonly IReferenceDataService _referenceService;

    public TeachersController(IReferenceDataService referenceService)
    {
        _referenceService = referenceService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetTeachers(CancellationToken cancellationToken)
    {
        var teachers = await _referenceService.GetTeachersAsync(cancellationToken);
        return Ok(teachers);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> CreateTeacher([FromBody] TeacherDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.CreateTeacherAsync(request.FullName, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NAME" ? 409 : 400, new { message = result.Message });

        return CreatedAtAction(nameof(GetTeachers), new { id = ((TeacherEntity)result.Data!).Id }, result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateTeacher(Guid id, [FromBody] TeacherDto request, CancellationToken cancellationToken)
    {
        var result = await _referenceService.UpdateTeacherAsync(id, request.FullName, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "DUPLICATE_NAME" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteTeacher(Guid id, CancellationToken cancellationToken)
    {
        var result = await _referenceService.DeleteTeacherAsync(id, cancellationToken);
        if (!result.Success)
            return StatusCode(result.ErrorCode == "HAS_REFERENCES" ? 409 : 404, new { message = result.Message });

        return NoContent();
    }
}
