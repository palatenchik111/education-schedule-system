using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Controllers;

/// <summary>
/// Управление расписанием занятий
/// </summary>
[ApiController]
[Route("api/[controller]")]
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
    /// Получить расписание с фильтрацией
    /// </summary>
    /// <param name="groupId">Фильтр по группе (необязательно)</param>
    /// <param name="teacherId">Фильтр по преподавателю (необязательно)</param>
    /// <param name="roomId">Фильтр по аудитории (необязательно)</param>
    /// <param name="date">Фильтр по дате (необязательно)</param>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LessonEntity>), 200)]
    public async Task<IActionResult> GetSchedule(
        [FromQuery] Guid? groupId,
        [FromQuery] Guid? teacherId,
        [FromQuery] Guid? roomId,
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        var query = _db.Lessons.AsQueryable();

        if (groupId.HasValue)
            query = query.Where(l => l.GroupId == groupId.Value);

        if (teacherId.HasValue)
            query = query.Where(l => l.TeacherId == teacherId.Value);

        if (roomId.HasValue)
            query = query.Where(l => l.RoomId == roomId.Value);

        if (date.HasValue)
            query = query.Where(l => l.Date == date.Value);

        var lessons = await query
            .OrderBy(l => l.Date)
            .ThenBy(l => l.StartTime)
            .ToListAsync(cancellationToken);

        return Ok(lessons);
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

        var isSuccess = await _lessonService.CreateLessonAsync(request, cancellationToken);

        if (!isSuccess)
        {
            return Conflict(new
            {
                message = "Обнаружен конфликт расписания",
                details = "Проверьте время, аудиторию или преподавателя"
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
    /// Опубликовать занятие (изменить статус на Published)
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
    /// Отменить занятие (изменить статус на Cancelled)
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
