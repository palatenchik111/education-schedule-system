using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using ElectronicSchedule.Conflicts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/schedule")]
[Produces("application/json")]
public class ScheduleController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly LessonService _lessonService;
    private readonly IConflictCheckService _conflictCheckService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ScheduleController(
        ApplicationDbContext db,
        LessonService lessonService,
        IConflictCheckService conflictCheckService,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _lessonService = lessonService;
        _conflictCheckService = conflictCheckService;
        _httpContextAccessor = httpContextAccessor;
    }

    private string? GetCurrentUserName()
    {
        return _httpContextAccessor.HttpContext?.User?.Identity?.Name;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<LessonViewDto>), 200)]
    public async Task<IActionResult> GetSchedule(
        [FromQuery] Guid? groupId,
        [FromQuery] Guid? teacherId,
        [FromQuery] Guid? roomId,
        [FromQuery] Guid? disciplineId,
        [FromQuery] DateOnly? date,
        [FromQuery] bool onlyPublished = false,
        CancellationToken cancellationToken = default)
    {
        var query =
            from lesson in _db.Lessons
            join g in _db.Groups on lesson.GroupId equals g.Id
            join t in _db.Teachers on lesson.TeacherId equals t.Id
            join d in _db.Disciplines on lesson.DisciplineId equals d.Id
            join r in _db.Rooms on lesson.RoomId equals r.Id
            select new { lesson, g, t, d, r };

        if (groupId.HasValue) query = query.Where(x => x.lesson.GroupId == groupId.Value);
        if (teacherId.HasValue) query = query.Where(x => x.lesson.TeacherId == teacherId.Value);
        if (roomId.HasValue) query = query.Where(x => x.lesson.RoomId == roomId.Value);
        if (disciplineId.HasValue) query = query.Where(x => x.lesson.DisciplineId == disciplineId.Value);
        if (date.HasValue) query = query.Where(x => x.lesson.Date == date.Value);
        if (onlyPublished) query = query.Where(x => x.lesson.Status == "Published");

        var result = await query
            .OrderBy(x => x.lesson.Date)
            .ThenBy(x => x.lesson.StartTime)
            .Select(x => new LessonViewDto(
                x.lesson.Id, x.g.Name, x.t.FullName, x.d.Name, x.r.Number,
                x.lesson.Date, x.lesson.StartTime, x.lesson.EndTime, x.lesson.LessonType, x.lesson.Status))
            .ToListAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("lessons/{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LessonEntity), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetLessonById(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);
        return lesson == null ? NotFound(new { message = "Занятие не найдено" }) : Ok(lesson);
    }

    [HttpGet("lessons/{id}/history")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<LessonHistoryEntity>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetLessonHistory(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);
        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        var history = await _db.LessonHistories
            .Where(h => h.LessonId == id)
            .OrderByDescending(h => h.ChangedAt)
            .ToListAsync(cancellationToken);

        return Ok(history);
    }

    [HttpPost("lessons")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(LessonEntity), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> CreateLesson([FromBody] CreateLessonRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Некорректные данные", errors = ModelState });

        var result = await _lessonService.CreateLessonAsync(request, GetCurrentUserName(), cancellationToken);
        if (!result.Success)
        {
            var statusCode = result.ErrorCode?.Contains("CONFLICT") == true ? 409 : 400;
            if (statusCode == 409 && result.Data is IEnumerable<ConflictInfo> conflicts)
            {
                return StatusCode(statusCode, new { message = result.Message, errorCode = result.ErrorCode, conflicts });
            }
            return StatusCode(statusCode, new { message = result.Message, errorCode = result.ErrorCode });
        }

        return CreatedAtAction(nameof(GetLessonById), new { id = ((LessonEntity)result.Data!).Id }, result.Data);
    }

    [HttpPut("lessons/{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> UpdateLesson(Guid id, [FromBody] CreateLessonRequest request, CancellationToken cancellationToken)
    {
        var result = await _lessonService.UpdateLessonAsync(id, request, GetCurrentUserName(), cancellationToken);
        if (!result.Success)
        {
            var statusCode = result.ErrorCode?.Contains("CONFLICT") == true ? 409 : 404;
            if (statusCode == 409 && result.Data is IEnumerable<ConflictInfo> conflicts)
            {
                return StatusCode(statusCode, new { message = result.Message, errorCode = result.ErrorCode, conflicts });
            }
            return StatusCode(statusCode, new { message = result.Message, errorCode = result.ErrorCode });
        }
        return NoContent();
    }

    [HttpPost("lessons/{id}/publish")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> PublishLesson(Guid id, CancellationToken cancellationToken)
    {
        var result = await _lessonService.PublishLessonAsync(id, GetCurrentUserName(), cancellationToken);
        if (!result.Success)
        {
            var statusCode = result.ErrorCode?.Contains("CONFLICT") == true ? 409 : 404;
            if (statusCode == 409 && result.Data is IEnumerable<ConflictInfo> conflicts)
            {
                return StatusCode(statusCode, new { message = result.Message, errorCode = result.ErrorCode, conflicts });
            }
            return StatusCode(statusCode, new { message = result.Message, errorCode = result.ErrorCode });
        }
        return NoContent();
    }

    [HttpDelete("lessons/{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> CancelLesson(Guid id, CancellationToken cancellationToken)
    {
        var result = await _lessonService.CancelLessonAsync(id, GetCurrentUserName(), cancellationToken);
        if (!result.Success)
            return NotFound(new { message = result.Message, errorCode = result.ErrorCode });
        return NoContent();
    }

    [HttpPost("check-conflicts")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CheckConflictsResponse), 200)]
    public async Task<ActionResult<CheckConflictsResponse>> CheckConflicts([FromBody] CheckConflictsRequest request)
    {
        var result = await _conflictCheckService.CheckConflictsAsync(request);
        return Ok(result);
    }
}
