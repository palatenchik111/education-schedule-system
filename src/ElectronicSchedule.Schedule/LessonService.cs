using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectronicSchedule.Schedule;

/// <summary>
/// Сервис управления занятиями. Содержит бизнес-логику создания, редактирования,
/// отмены и публикации занятий.
/// </summary>
public class LessonService
{
    private readonly DbContext _db;
    private readonly IConflictCheckService _conflictCheckService;
    private readonly IReferenceDataService _referenceService;
    private readonly ILogger<LessonService> _logger;

    public LessonService(
        DbContext db,
        IConflictCheckService conflictCheckService,
        IReferenceDataService referenceService,
        ILogger<LessonService> logger)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _conflictCheckService = conflictCheckService ?? throw new ArgumentNullException(nameof(conflictCheckService));
        _referenceService = referenceService ?? throw new ArgumentNullException(nameof(referenceService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Создание нового занятия с проверкой конфликтов и справочных данных.
    /// </summary>
    public async Task<OperationResult> CreateLessonAsync(
        CreateLessonRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return OperationResult.Fail("NULL_REQUEST", "Запрос не может быть null");

        // Проверка справочных данных
        var refResult = await _referenceService.ValidateLessonReferencesAsync(
            request.GroupId, request.TeacherId, request.DisciplineId, request.RoomId,
            cancellationToken);
        if (!refResult.Success)
            return refResult;

        // Проверка конфликтов
        var conflictRequest = new CheckConflictRequest(
            LessonId: null,
            request.GroupId, request.TeacherId, request.RoomId,
            request.Date, request.StartTime, request.EndTime);

        var conflictResult = await _conflictCheckService.CheckAsync(conflictRequest, cancellationToken);
        if (!conflictResult.Success)
        {
            return OperationResult.Fail(
                conflictResult.ErrorCode ?? "CONFLICT",
                $"Обнаружен конфликт: {string.Join(", ", conflictResult.Conflicts.Select(c => c.Description))}");
        }

        // Создание занятия
        var lesson = new LessonEntity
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

        _db.Set<LessonEntity>().Add(lesson);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Создано занятие {LessonId}", lesson.Id);
        return OperationResult.Ok("Занятие создано", lesson);
    }

    /// <summary>
    /// Редактирование (перенос) занятия с проверкой конфликтов.
    /// </summary>
    public async Task<OperationResult> UpdateLessonAsync(
        Guid lessonId,
        CreateLessonRequest request,
        CancellationToken cancellationToken = default)
    {
        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        // Проверка справочных данных
        var refResult = await _referenceService.ValidateLessonReferencesAsync(
            request.GroupId, request.TeacherId, request.DisciplineId, request.RoomId,
            cancellationToken);
        if (!refResult.Success)
            return refResult;

        // Проверка конфликтов (исключая текущее занятие)
        var conflictRequest = new CheckConflictRequest(
            LessonId: lessonId,
            request.GroupId, request.TeacherId, request.RoomId,
            request.Date, request.StartTime, request.EndTime);

        var conflictResult = await _conflictCheckService.CheckAsync(conflictRequest, cancellationToken);
        if (!conflictResult.Success)
        {
            return OperationResult.Fail(
                conflictResult.ErrorCode ?? "CONFLICT",
                $"Невозможно перенести занятие: {string.Join(", ", conflictResult.Conflicts.Select(c => c.Description))}");
        }

        // Обновление
        lesson.GroupId = request.GroupId;
        lesson.TeacherId = request.TeacherId;
        lesson.DisciplineId = request.DisciplineId;
        lesson.RoomId = request.RoomId;
        lesson.Date = request.Date;
        lesson.StartTime = request.StartTime;
        lesson.EndTime = request.EndTime;
        lesson.LessonType = request.LessonType;

        if (lesson.Status == "Cancelled")
            lesson.Status = "Draft";

        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Обновлено занятие {LessonId}", lessonId);
        return OperationResult.Ok("Занятие обновлено");
    }

    /// <summary>
    /// Отмена занятия (изменение статуса на Cancelled).
    /// </summary>
    public async Task<OperationResult> CancelLessonAsync(
        Guid lessonId,
        CancellationToken cancellationToken = default)
    {
        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        if (lesson.Status == "Cancelled")
            return OperationResult.Fail("ALREADY_CANCELLED", "Занятие уже отменено");

        lesson.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Отменено занятие {LessonId}", lessonId);
        return OperationResult.Ok("Занятие отменено");
    }

    /// <summary>
    /// Публикация занятия (изменение статуса на Published).
    /// </summary>
    public async Task<OperationResult> PublishLessonAsync(
        Guid lessonId,
        CancellationToken cancellationToken = default)
    {
        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        if (lesson.Status == "Published")
            return OperationResult.Fail("ALREADY_PUBLISHED", "Занятие уже опубликовано");

        if (lesson.Status == "Cancelled")
            return OperationResult.Fail("CANNOT_PUBLISH_CANCELLED", "Нельзя опубликовать отменённое занятие");

        lesson.Status = "Published";
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Опубликовано занятие {LessonId}", lessonId);
        return OperationResult.Ok("Занятие опубликовано");
    }
}
