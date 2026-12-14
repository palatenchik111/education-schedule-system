using ElectronicSchedule.Contracts;
using ElectronicSchedule.Conflicts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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

    private static OperationResult? ValidateLessonRequest(CreateLessonRequest? request)
    {
        if (request is null)
            return OperationResult.Fail("NULL_REQUEST", "Запрос не может быть null");

        if (request.GroupId == Guid.Empty)
            return OperationResult.Fail("INVALID_GROUP", "Не указан идентификатор группы");

        if (request.TeacherId == Guid.Empty)
            return OperationResult.Fail("INVALID_TEACHER", "Не указан идентификатор преподавателя");

        if (request.DisciplineId == Guid.Empty)
            return OperationResult.Fail("INVALID_DISCIPLINE", "Не указан идентификатор дисциплины");

        if (request.RoomId == Guid.Empty)
            return OperationResult.Fail("INVALID_ROOM", "Не указан идентификатор аудитории");

        if (request.StartTime >= request.EndTime)
            return OperationResult.Fail("INVALID_TIME_RANGE", "Время начала должно быть раньше времени окончания");

        if (string.IsNullOrWhiteSpace(request.LessonType))
            return OperationResult.Fail("INVALID_LESSON_TYPE", "Не указан тип занятия");

        if (!LessonConstants.AllowedLessonTypes.Contains(request.LessonType))
            return OperationResult.Fail(
                "INVALID_LESSON_TYPE",
                $"Недопустимый тип занятия. Разрешённые значения: {string.Join(", ", LessonConstants.AllowedLessonTypes)}");

        return null;
    }

    public async Task<OperationResult> CreateLessonAsync(
        CreateLessonRequest request,
        string? changedBy = null,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateLessonRequest(request);
        if (validationError != null)
            return validationError;

        var refResult = await _referenceService.ValidateLessonReferencesAsync(
            request!.GroupId, request.TeacherId, request.DisciplineId, request.RoomId,
            cancellationToken);
        if (!refResult.Success)
            return refResult;

        using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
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
                await transaction.RollbackAsync(cancellationToken);
                return OperationResult.Fail(
                    "CONFLICT",
                    $"Обнаружен конфликт: {string.Join(", ", conflictResult.Conflicts.Select(c => c.Description))}",
                    conflictResult.Conflicts);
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

            await AddHistoryAsync(lesson.Id, "Created", null, "Draft", changedBy, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Создано занятие {LessonId}", lesson.Id);
            return OperationResult.Ok("Занятие создано", lesson);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Ошибка создания занятия");
            return OperationResult.Fail("INTERNAL_ERROR", "Внутренняя ошибка сервера");
        }
    }

    public async Task<OperationResult> UpdateLessonAsync(
        Guid lessonId,
        CreateLessonRequest request,
        string? changedBy = null,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateLessonRequest(request);
        if (validationError != null)
            return validationError;

        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        if (lesson.Status == "Published")
            return OperationResult.Fail("CANNOT_EDIT_PUBLISHED", "Нельзя редактировать опубликованное занятие. Сначала отмените его.");

        var refResult = await _referenceService.ValidateLessonReferencesAsync(
            request!.GroupId, request.TeacherId, request.DisciplineId, request.RoomId,
            cancellationToken);
        if (!refResult.Success)
            return refResult;

        using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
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
                await transaction.RollbackAsync(cancellationToken);
                return OperationResult.Fail(
                    "CONFLICT",
                    $"Невозможно перенести занятие: {string.Join(", ", conflictResult.Conflicts.Select(c => c.Description))}",
                    conflictResult.Conflicts);
            }

            var oldDate = lesson.Date.ToString();
            var oldRoomId = lesson.RoomId.ToString();
            var oldTeacherId = lesson.TeacherId.ToString();
            var oldGroupId = lesson.GroupId.ToString();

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

            await AddHistoryAsync(
                lessonId, "Updated", lesson.Status, lesson.Status, changedBy,
                oldDate, request.Date.ToString(),
                oldRoomId, request.RoomId.ToString(),
                oldTeacherId, request.TeacherId.ToString(),
                oldGroupId, request.GroupId.ToString(),
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Обновлено занятие {LessonId}", lessonId);
            return OperationResult.Ok("Занятие обновлено");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Ошибка обновления занятия");
            return OperationResult.Fail("INTERNAL_ERROR", "Внутренняя ошибка сервера");
        }
    }

    public async Task<OperationResult> CancelLessonAsync(
        Guid lessonId,
        string? changedBy = null,
        CancellationToken cancellationToken = default)
    {
        if (lessonId == Guid.Empty)
            return OperationResult.Fail("INVALID_ID", "Не указан идентификатор занятия");

        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        if (lesson.Status == "Cancelled")
            return OperationResult.Fail("ALREADY_CANCELLED", "Занятие уже отменено");

        var oldStatus = lesson.Status;
        lesson.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);

        await AddHistoryAsync(lessonId, "Cancelled", oldStatus, "Cancelled", changedBy, cancellationToken);

        _logger.LogInformation("Отменено занятие {LessonId}", lessonId);
        return OperationResult.Ok("Занятие отменено");
    }

    public async Task<OperationResult> PublishLessonAsync(
        Guid lessonId,
        string? changedBy = null,
        CancellationToken cancellationToken = default)
    {
        if (lessonId == Guid.Empty)
            return OperationResult.Fail("INVALID_ID", "Не указан идентификатор занятия");

        var lesson = await _db.Set<LessonEntity>().FindAsync(new object[] { lessonId }, cancellationToken);
        if (lesson == null)
            return OperationResult.Fail("LESSON_NOT_FOUND", "Занятие не найдено");

        if (lesson.Status == "Published")
            return OperationResult.Fail("ALREADY_PUBLISHED", "Занятие уже опубликовано");

        if (lesson.Status == "Cancelled")
            return OperationResult.Fail("CANNOT_PUBLISH_CANCELLED", "Нельзя опубликовать отменённое занятие");

        using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var conflictRequest = new CheckConflictsRequest
            {
                Id = lessonId,
                GroupId = lesson.GroupId,
                TeacherId = lesson.TeacherId,
                DisciplineId = lesson.DisciplineId,
                RoomId = lesson.RoomId,
                Date = lesson.Date,
                StartTime = lesson.StartTime,
                EndTime = lesson.EndTime
            };

            var conflictResult = await _conflictCheckService.CheckConflictsAsync(conflictRequest, cancellationToken);
            if (conflictResult.HasConflicts)
            {
                await transaction.RollbackAsync(cancellationToken);
                return OperationResult.Fail(
                    "CONFLICT",
                    $"Невозможно опубликовать: {string.Join(", ", conflictResult.Conflicts.Select(c => c.Description))}",
                    conflictResult.Conflicts);
            }

            var oldStatus = lesson.Status;
            lesson.Status = "Published";
            await _db.SaveChangesAsync(cancellationToken);

            await AddHistoryAsync(lessonId, "Published", oldStatus, "Published", changedBy, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Опубликовано занятие {LessonId}", lessonId);
            return OperationResult.Ok("Занятие опубликовано");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Ошибка публикации занятия");
            return OperationResult.Fail("INTERNAL_ERROR", "Внутренняя ошибка сервера");
        }
    }

    private async Task AddHistoryAsync(
        Guid lessonId,
        string actionType,
        string? oldStatus,
        string? newStatus,
        string? changedBy,
        CancellationToken cancellationToken = default)
    {
        var history = new LessonHistoryEntity
        {
            Id = Guid.NewGuid(),
            LessonId = lessonId,
            ActionType = actionType,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedBy = changedBy,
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
        string? changedBy,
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
            ChangedBy = changedBy,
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
