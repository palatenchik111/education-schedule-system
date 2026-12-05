using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectronicSchedule.Conflicts;

/// <summary>
/// Реализация проверки конфликтов расписания с использованием реальной БД.
/// </summary>
public class ConflictCheckService : IConflictCheckService
{
    private readonly DbContext _db;
    private readonly ILogger<ConflictCheckService> _logger;
    private static readonly IReadOnlyList<ConflictDto> EmptyConflicts = Array.Empty<ConflictDto>();

    public ConflictCheckService(DbContext db, ILogger<ConflictCheckService> logger)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ConflictCheckResult> CheckAsync(
        CheckConflictRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        _logger.LogInformation(
            "Начало проверки конфликтов. LessonId: {LessonId}, Date: {Date}, Time: {StartTime}-{EndTime}",
            request.LessonId, request.Date, request.StartTime, request.EndTime);

        if (request.StartTime >= request.EndTime)
        {
            _logger.LogWarning("Некорректный временной интервал: {StartTime} - {EndTime}",
                request.StartTime, request.EndTime);

            return new ConflictCheckResult(false, ConflictErrorCodes.InvalidTimeRange,
                new List<ConflictDto>
                {
                    new ConflictDto("InvalidTimeRange", null, "Время начала должно быть раньше времени окончания")
                });
        }

        var conflicts = new List<ConflictDto>();
        var lessons = _db.Set<LessonEntity>();

        var baseQuery = lessons
            .Where(l => l.Date == request.Date)
            .Where(l => l.Status != "Cancelled")
            .Where(l => request.LessonId == null || l.Id != request.LessonId.Value);

        // Проверка занятости аудитории
        var roomConflictLesson = await baseQuery
            .FirstOrDefaultAsync(l => l.RoomId == request.RoomId &&
                                      l.StartTime < request.EndTime &&
                                      l.EndTime > request.StartTime, cancellationToken);

        if (roomConflictLesson != null)
        {
            conflicts.Add(new ConflictDto("Room", roomConflictLesson.Id, "Аудитория уже занята в это время"));
        }

        // Проверка занятости преподавателя
        var teacherConflictLesson = await baseQuery
            .FirstOrDefaultAsync(l => l.TeacherId == request.TeacherId &&
                                      l.StartTime < request.EndTime &&
                                      l.EndTime > request.StartTime, cancellationToken);

        if (teacherConflictLesson != null)
        {
            conflicts.Add(new ConflictDto("Teacher", teacherConflictLesson.Id, "Преподаватель уже ведет занятие в это время"));
        }

        // Проверка занятости учебной группы
        var groupConflictLesson = await baseQuery
            .FirstOrDefaultAsync(l => l.GroupId == request.GroupId &&
                                      l.StartTime < request.EndTime &&
                                      l.EndTime > request.StartTime, cancellationToken);

        if (groupConflictLesson != null)
        {
            conflicts.Add(new ConflictDto("Group", groupConflictLesson.Id, "Учебная группа уже имеет занятие в это время"));
        }

        if (conflicts.Count > 0)
        {
            string mainErrorCode = conflicts.Any(c => c.Type == "Room") ? ConflictErrorCodes.RoomConflict :
                                   conflicts.Any(c => c.Type == "Teacher") ? ConflictErrorCodes.TeacherConflict :
                                   ConflictErrorCodes.GroupConflict;

            _logger.LogWarning("Обнаружены конфликты: {Conflicts}", string.Join(", ", conflicts.Select(c => c.Type)));
            return new ConflictCheckResult(false, mainErrorCode, conflicts);
        }

        _logger.LogInformation("Проверка конфликтов завершена успешно");
        return new ConflictCheckResult(true, null, EmptyConflicts);
    }
}
