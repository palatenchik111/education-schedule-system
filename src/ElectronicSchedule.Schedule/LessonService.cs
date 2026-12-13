using ElectronicSchedule.Contracts;
using ElectronicSchedule.Conflicts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectronicSchedule.Schedule;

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

    public async Task<OperationResult> CreateLessonAsync(
        CreateLessonRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return OperationResult.Fail("NULL_REQUEST", "Запрос не может быть null");

        var refResult = await _referenceService.ValidateLessonReferencesAsync(
            request.GroupId, request.TeacherId, request.DisciplineId, request.RoomId,
            cancellationToken);
        if (!refResult.Success)
            return refResult;

        var conflictRequest = new CheckConflictsRequest
        {
            GroupId = request.GroupId,
            TeacherId = request.TeacherId,
            DisciplineId = request.DisciplineId,
            RoomId = request.RoomId,
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };

        var conflictResult = await _conflictCheckService.CheckConflictsAsync(conflictRequest, cancellationToken);
        if (conflictResult.HasConflicts)
        {
            return OperationResult.Fail(
                "CONFLICT",
                $"Обнаружен конфликт: {string.Join(", ", conflictResult.Conflicts.Select(c => c.Description))}");
        }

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

        // Запись истории создания
        await AddHistoryAsync(lesson.Id, "Created", null, "Draft", cancellationToken);

        _logger.LogInformation("Создано занятие {LessonId}", lesson.Id);
        return OperationResult.Ok("Занятие создано", lesson);
    }

    public async Task<OperationResult> UpdateLessonAsync(
        Guid lessonId,
        CreateLessonRequest request,
        CancellationToken cancellationToken = default)
    {
        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        // Проверка допустимости редактирования
        if (lesson.Status == "Published")
        {
            return OperationResult.Fail("CANNOT_EDIT_PUBLISHED", "Нельзя редактировать опубликованное занятие. Сначала отмените его.");
        }

        var refResult = await _referenceService.ValidateLessonReferencesAsync(
            request.GroupId, request.TeacherId, request.DisciplineId, request.RoomId,
            cancellationToken);
        if (!refResult.Success)
            return refResult;

        var conflictRequest = new CheckConflictsRequest
        {
            Id = lessonId,
            GroupId = request.GroupId,
            TeacherId = request.TeacherId,
            DisciplineId = request.DisciplineId,
            RoomId = request.RoomId,
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };

        var conflictResult = await _conflictCheckService.CheckConflictsAsync(conflictRequest, cancellationToken);
        if (conflictResult.HasConflicts)
        {
            return OperationResult.Fail(
                "CONFLICT",
                $"Невозможно перенести занятие: {string.Join(", ", conflictResult.Conflicts.Select(c => c.Description))}");
        }

        // Сохраняем старые значения для истории
        var oldDate = lesson.Date.ToString();
        var oldRoomId = lesson.RoomId.ToString();
        var oldTeacherId = lesson.TeacherId.ToString();
        var oldGroupId = lesson.GroupId.ToString();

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

        // Запись истории редактирования
        await AddHistoryAsync(
            lessonId, "Updated", lesson.Status, lesson.Status,
            oldDate, request.Date.ToString(),
            oldRoomId, request.RoomId.ToString(),
            oldTeacherId, request.TeacherId.ToString(),
            oldGroupId, request.GroupId.ToString(),
            cancellationToken);

        _logger.LogInformation("Обновлено занятие {LessonId}", lessonId);
        return OperationResult.Ok("Занятие обновлено");
    }

    public async Task<OperationResult> CancelLessonAsync(
        Guid lessonId,
        CancellationToken cancellationToken = default)
    {
        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        // Проверка допустимости перехода
        if (lesson.Status == "Cancelled")
            return OperationResult.Fail("ALREADY_CANCELLED", "Занятие уже отменено");

        var oldStatus = lesson.Status;
        lesson.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);

        // Запись истории отмены
        await AddHistoryAsync(lessonId, "Cancelled", oldStatus, "Cancelled", cancellationToken);

        _logger.LogInformation("Отменено занятие {LessonId}", lessonId);
        return OperationResult.Ok("Занятие отменено");
    }

    public async Task<OperationResult> PublishLessonAsync(
        Guid lessonId,
        CancellationToken cancellationToken = default)
    {
        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        // Проверка допустимости перехода
        if (lesson.Status == "Published")
            return OperationResult.Fail("ALREADY_PUBLISHED", "Занятие уже опубликовано");

        if (lesson.Status == "Cancelled")
            return OperationResult.Fail("CANNOT_PUBLISH_CANCELLED", "Нельзя опубликовать отменённое занятие");

        var oldStatus = lesson.Status;
        lesson.Status = "Published";
        await _db.SaveChangesAsync(cancellationToken);

        // Запись истории публикации
        await AddHistoryAsync(lessonId, "Published", oldStatus, "Published", cancellationToken);

        _logger.LogInformation("Опубликовано занятие {LessonId}", lessonId);
        return OperationResult.Ok("Занятие опубликовано");
    }

    private async Task AddHistoryAsync(
        Guid lessonId,
        string actionType,
        string? oldStatus,
        string? newStatus,
        CancellationToken cancellationToken = default)
    {
        var history = new LessonHistoryEntity
        {
            Id = Guid.NewGuid(),
            LessonId = lessonId,
            ActionType = actionType,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedAt = DateTime.UtcNow
        };

        _db.Set<LessonHistoryEntity>().Add(history);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task AddHistoryAsync(
        Guid lessonId,
        string actionType,
        string? oldStatus,
        string? newStatus,
        string? oldDate,
        string? newDate,
        string? oldRoomId,
        string? newRoomId,
        string? oldTeacherId,
        string? newTeacherId,
        string? oldGroupId,
        string? newGroupId,
        CancellationToken cancellationToken = default)
    {
        var history = new LessonHistoryEntity
        {
            Id = Guid.NewGuid(),
            LessonId = lessonId,
            ActionType = actionType,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            OldDate = oldDate,
            NewDate = newDate,
            OldRoomId = oldRoomId,
            NewRoomId = newRoomId,
            OldTeacherId = oldTeacherId,
            NewTeacherId = newTeacherId,
            OldGroupId = oldGroupId,
            NewGroupId = newGroupId,
            ChangedAt = DateTime.UtcNow
        };

        _db.Set<LessonHistoryEntity>().Add(history);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
