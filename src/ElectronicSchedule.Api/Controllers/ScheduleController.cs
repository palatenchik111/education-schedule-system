using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Api.Models;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

/// <summary>
/// Управление расписанием занятий
/// </summary>
[ApiController]
[Route("api/schedule")]
[Produces("application/json")]
public class ScheduleController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly LessonCreationService _lessonService;

    public ScheduleController(ApplicationDbContext db, LessonCreationService lessonService)
    {
        _db = db;
        _lessonService = lessonService;
    }

    /// <summary>
    /// Получить расписание с фильтрацией по группе, преподавателю, аудитории и дате
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LessonViewDto>), 200)]
    public async Task<IActionResult> GetSchedule(
        [FromQuery] Guid? groupId,
        [FromQuery] Guid? teacherId,
        [FromQuery] Guid? roomId,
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

        if (groupId.HasValue)
            query = query.Where(x => x.lesson.GroupId == groupId.Value);

        if (teacherId.HasValue)
            query = query.Where(x => x.lesson.TeacherId == teacherId.Value);

        if (roomId.HasValue)
            query = query.Where(x => x.lesson.RoomId == roomId.Value);

        if (date.HasValue)
            query = query.Where(x => x.lesson.Date == date.Value);

        if (onlyPublished)
            query = query.Where(x => x.lesson.Status == "Published");

        var result = await query
            .OrderBy(x => x.lesson.Date)
            .ThenBy(x => x.lesson.StartTime)
            .Select(x => new LessonViewDto(
                x.lesson.Id,
                x.g.Name,
                x.t.FullName,
                x.d.Name,
                x.r.Number,
                x.lesson.Date,
                x.lesson.StartTime,
                x.lesson.EndTime,
                x.lesson.LessonType,
                x.lesson.Status))
            .ToListAsync(cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Получить занятие по идентификатору
    /// </summary>
    [HttpGet("lessons/{id}")]
    [ProducesResponseType(typeof(LessonEntity), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetLessonById(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);

        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        return Ok(lesson);
    }

    /// <summary>
    /// Создать новое занятие с проверкой конфликтов
    /// </summary>
    [HttpPost("lessons")]
    [ProducesResponseType(typeof(LessonEntity), 201)]
    [ProducesResponseType(409)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateLesson(
        [FromBody] CreateLessonRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var referencesExist =
            await _db.Groups.AnyAsync(g => g.Id == request.GroupId, cancellationToken) &&
            await _db.Teachers.AnyAsync(t => t.Id == request.TeacherId, cancellationToken) &&
            await _db.Disciplines.AnyAsync(d => d.Id == request.DisciplineId, cancellationToken) &&
            await _db.Rooms.AnyAsync(r => r.Id == request.RoomId, cancellationToken);

        if (!referencesExist)
            return BadRequest(new { message = "Указаны несуществующие справочные данные" });

        var isSuccess = await _lessonService.CreateLessonAsync(request, cancellationToken);

        if (!isSuccess)
        {
            return Conflict(new
            {
                message = "Обнаружен конфликт расписания",
                details = "Проверьте корректность временного интервала и занятость аудитории"
            });
        }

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

    /// <summary>
    /// Опубликовать занятие
    /// </summary>
    [HttpPost("lessons/{id}/publish")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> PublishLesson(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);

        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        lesson.Status = "Published";
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Отменить занятие
    /// </summary>
    [HttpDelete("lessons/{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CancelLesson(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _db.Lessons.FindAsync(new object[] { id }, cancellationToken);

        if (lesson == null)
            return NotFound(new { message = "Занятие не найдено" });

        lesson.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
