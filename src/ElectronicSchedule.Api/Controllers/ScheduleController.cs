using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Api.Models;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/schedule")]
[Produces("application/json")]
public class ScheduleController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly LessonCreationService _lessonService;
    private readonly IConflictCheckService _conflictCheckService;

    public ScheduleController(
        ApplicationDbContext db,
        LessonCreationService lessonService,
        IConflictCheckService conflictCheckService)
    {
        _db = db;
        _lessonService = lessonService;
        _conflictCheckService = conflictCheckService;
    }

    [HttpGet]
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
    [ProducesResponseType(typeof(LessonEntity), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetLessonById(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);
        if (lesson == null) return NotFound(new { message = "Занятие не найдено" });
        return Ok(lesson);
    }

    [HttpPost("lessons")]
    [ProducesResponseType(typeof(LessonEntity), 201)]
    [ProducesResponseType(409)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateLesson([FromBody] CreateLessonRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var referencesExist =
            await _db.Groups.AnyAsync(g => g.Id == request.GroupId, cancellationToken) &&
            await _db.Teachers.AnyAsync(t => t.Id == request.TeacherId, cancellationToken) &&
            await _db.Disciplines.AnyAsync(d => d.Id == request.DisciplineId, cancellationToken) &&
            await _db.Rooms.AnyAsync(r => r.Id == request.RoomId, cancellationToken);

        if (!referencesExist)
            return BadRequest(new { message = "Указаны несуществующие справочные данные" });

        var isSuccess = await _lessonService.CreateLessonAsync(request, cancellationToken);
        if (!isSuccess)
            return Conflict(new { message = "Обнаружен конфликт расписания" });

        var newLesson = new LessonEntity
        {
            Id = Guid.NewGuid(),
            GroupId = request.GroupId,
            TeacherId = request.TeacherId,
            DisciplineId = request.DisciplineId,
            RoomId = request.RoomId,
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            LessonType = request.LessonType,
            Status = "Draft"
        };

        _db.Lessons.Add(newLesson);
        await _db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetLessonById), new { id = newLesson.Id }, newLesson);
    }

    [HttpPut("lessons/{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> UpdateLesson(Guid id, [FromBody] UpdateLessonRequest request, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);
        if (lesson == null) return NotFound(new { message = "Занятие не найдено" });

        var conflictRequest = new CheckConflictRequest(
            LessonId: id,
            request.GroupId, request.TeacherId, request.RoomId,
            request.Date, request.StartTime, request.EndTime);

        var conflictResult = await _conflictCheckService.CheckAsync(conflictRequest, cancellationToken);
        if (!conflictResult.Success)
            return Conflict(new { message = "Невозможно перенести занятие: обнаружен конфликт", conflicts = conflictResult.Conflicts });

        lesson.GroupId = request.GroupId;
        lesson.TeacherId = request.TeacherId;
        lesson.DisciplineId = request.DisciplineId;
        lesson.RoomId = request.RoomId;
        lesson.Date = request.Date;
        lesson.StartTime = request.StartTime;
        lesson.EndTime = request.EndTime;
        lesson.LessonType = request.LessonType;
        if (lesson.Status == "Cancelled") lesson.Status = "Draft";

        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("lessons/{id}/publish")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> PublishLesson(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);
        if (lesson == null) return NotFound(new { message = "Занятие не найдено" });
        lesson.Status = "Published";
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("lessons/{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CancelLesson(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);
        if (lesson == null) return NotFound(new { message = "Занятие не найдено" });
        lesson.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

public record UpdateLessonRequest(
    Guid GroupId, Guid TeacherId, Guid DisciplineId, Guid RoomId,
    DateOnly Date, TimeOnly StartTime, TimeOnly EndTime, string LessonType);
