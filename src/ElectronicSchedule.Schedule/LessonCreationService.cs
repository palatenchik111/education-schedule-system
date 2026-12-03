using ElectronicSchedule.Contracts;
using Microsoft.Extensions.Logging;

namespace ElectronicSchedule.Schedule;

/// <summary>
/// Сервис создания занятий. Оркестрирует проверку конфликтов и сохранение.
/// </summary>
public class LessonCreationService
{
    private readonly IConflictCheckService _conflictCheckService;
    private readonly ILogger<LessonCreationService> _logger;

    public LessonCreationService(
        IConflictCheckService conflictCheckService,
        ILogger<LessonCreationService> logger)
    {
        _conflictCheckService = conflictCheckService ?? throw new ArgumentNullException(nameof(conflictCheckService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> CreateLessonAsync(
        CreateLessonRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Попытка создания занятия. GroupId: {GroupId}, TeacherId: {TeacherId}, RoomId: {RoomId}, Date: {Date}",
            request.GroupId,
            request.TeacherId,
            request.RoomId,
            request.Date);

        // Формируем запрос на проверку конфликтов
        var conflictRequest = new CheckConflictRequest(
            LessonId: null, // Новое занятие, не редактированое
            request.GroupId,
            request.TeacherId,
            request.RoomId,
            request.Date,
            request.StartTime,
            request.EndTime);

        // Вызов через контракт — мы не знаем, какая реализация стоит за интерфейсом
        var conflictResult = await _conflictCheckService.CheckAsync(conflictRequest, cancellationToken);

        // Отрицательный сценарий: обнаружен конфликт
        if (!conflictResult.Success)
        {
            _logger.LogError(
                "Создание занятия отменено. ErrorCode: {ErrorCode}, Conflicts: {ConflictCount}",
                conflictResult.ErrorCode,
                conflictResult.Conflicts.Count);

            foreach (var conflict in conflictResult.Conflicts)
            {
                _logger.LogWarning(
                    "Тип конфликта: {Type}, Описание: {Description}",
                    conflict.Type,
                    conflict.Description);
            }

            return false;
        }

        // Успешный сценарий: добавить сохранение в БД через EF Core
        _logger.LogInformation("Занятие успешно создано");
        return true;
    }
}
