using ElectronicSchedule.Contracts;
using Microsoft.Extensions.Logging;

namespace ElectronicSchedule.Conflicts;

/// <summary>
/// Реализация проверки конфликтов расписания.
/// </summary>
public class ConflictCheckService : IConflictCheckService
{
    private readonly ILogger<ConflictCheckService> _logger;

    // Занятая аудитория для демонстрации отрицательного сценария
    private static readonly Guid BusyRoomId = Guid.Parse("3c4d5e6f-3333-4444-5555-666677778888");

    // ИСПРАВЛЕНИЕ ДЕФЕКТА 2: кэшируем пустой список, чтобы избежать аллокации памяти
    private static readonly IReadOnlyList<ConflictDto> EmptyConflicts = Array.Empty<ConflictDto>();

    public ConflictCheckService(ILogger<ConflictCheckService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<ConflictCheckResult> CheckAsync(
        CheckConflictRequest request,
        CancellationToken cancellationToken = default)
    {
        // Журналирование с контекстом: передаем ключевые параметры
        _logger.LogInformation(
            "Начало проверки конфликтов. LessonId: {LessonId}, RoomId: {RoomId}, TeacherId: {TeacherId}, Date: {Date}",
            request.LessonId,
            request.RoomId,
            request.TeacherId,
            request.Date);

        // ИСПРАВЛЕНИЕ ДЕФЕКТА 1: Проверка временного интервала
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
                "INVALID_TIME_RANGE",
                new List<ConflictDto> { invalidConflict }));
        }

        // Имитация проверки занятости аудитории
        // Добавить запрос к БД через EF Core
        if (request.RoomId == BusyRoomId)
        {
            _logger.LogWarning("Обнаружен конфликт аудитории. RoomId: {RoomId}", request.RoomId);

            var roomConflict = new ConflictDto(
                "Room",
                Guid.NewGuid(),
                "Аудитория занята в указанное время");

            return Task.FromResult(new ConflictCheckResult(
                false,
                "ROOM_CONFLICT",
                new List<ConflictDto> { roomConflict }));
        }

        _logger.LogInformation("Проверка конфликтов завершена успешно");

        // ИСПРАВЛЕНИЕ ДЕФЕКТА 2: используем кэшированный пустой список
        return Task.FromResult(new ConflictCheckResult(true, null, EmptyConflicts));
    }
}
