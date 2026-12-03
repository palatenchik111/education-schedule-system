using ElectronicSchedule.Contracts;
using Microsoft.Extensions.Logging;

namespace ElectronicSchedule.Conflicts;

/// <summary>
/// Реализация проверки конфликтов расписания.
/// </summary>
public class ConflictCheckService : IConflictCheckService
{
    private readonly ILogger<ConflictCheckService> _logger;

    // ИСПРАВЛЕНИЕ 1: вынесли в константу с понятным именем
    private static readonly Guid DemoBusyRoomId = Guid.Parse("3c4d5e6f-3333-4444-5555-666677778888");

    // ИСПРАВЛЕНИЕ 5: кэшируем пустой список
    private static readonly IReadOnlyList<ConflictDto> EmptyConflicts = Array.Empty<ConflictDto>();

    public ConflictCheckService(ILogger<ConflictCheckService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<ConflictCheckResult> CheckAsync(
        CheckConflictRequest request,
        CancellationToken cancellationToken = default)
    {
        // ИСПРАВЛЕНИЕ 3: проверка на null
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        // Журналирование с контекстом
        _logger.LogInformation(
            "Начало проверки конфликтов. LessonId: {LessonId}, RoomId: {RoomId}, TeacherId: {TeacherId}, Date: {Date}",
            request.LessonId,
            request.RoomId,
            request.TeacherId,
            request.Date);

        // Проверка временного интервала
        if (request.StartTime >= request.EndTime)
        {
            _logger.LogWarning(
                "Некорректный временной интервал: {StartTime} - {EndTime}",
                request.StartTime,
                request.EndTime);

            var invalidConflict = new ConflictDto(
                "InvalidTimeRange",
                null,
                "Время начала должно быть раньше времени окончания");

            return Task.FromResult(new ConflictCheckResult(
                false,
                ConflictErrorCodes.InvalidTimeRange,
                new List<ConflictDto> { invalidConflict }));
        }

        // Имитация проверки занятости аудитории
        // Добавить БД
        if (request.RoomId == DemoBusyRoomId)
        {
            _logger.LogWarning("Обнаружен конфликт аудитории. RoomId: {RoomId}", request.RoomId);

            var roomConflict = new ConflictDto(
                "Room",
                Guid.NewGuid(),
                "Аудитория занята в указанное время");

            return Task.FromResult(new ConflictCheckResult(
                false,
                ConflictErrorCodes.RoomConflict,
                new List<ConflictDto> { roomConflict }));
        }

        _logger.LogInformation("Проверка конфликтов завершена успешно");

        // Используем кэшированный пустой список
        return Task.FromResult(new ConflictCheckResult(true, null, EmptyConflicts));
    }
}
