using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectronicSchedule.Reference;

/// <summary>
/// Реализация IReferenceDataService. Проверяет существование справочных сущностей.
/// </summary>
public class ReferenceService : IReferenceDataService
{
    private readonly DbContext _db;
    private readonly ILogger<ReferenceService> _logger;

    public ReferenceService(DbContext db, ILogger<ReferenceService> logger)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<OperationResult> ValidateLessonReferencesAsync(
        Guid groupId, Guid teacherId, Guid disciplineId, Guid roomId,
        CancellationToken cancellationToken = default)
    {
        if (groupId == Guid.Empty)
            return OperationResult.Fail("EMPTY_GROUP_ID", "Идентификатор группы не указан");
        if (teacherId == Guid.Empty)
            return OperationResult.Fail("EMPTY_TEACHER_ID", "Идентификатор преподавателя не указан");
        if (disciplineId == Guid.Empty)
            return OperationResult.Fail("EMPTY_DISCIPLINE_ID", "Идентификатор дисциплины не указан");
        if (roomId == Guid.Empty)
            return OperationResult.Fail("EMPTY_ROOM_ID", "Идентификатор аудитории не указан");

        var groupExists = await _db.Set<GroupEntity>().AnyAsync(g => g.Id == groupId, cancellationToken);
        if (!groupExists)
            return OperationResult.Fail("GROUP_NOT_FOUND", "Учебная группа не найдена");

        var teacherExists = await _db.Set<TeacherEntity>().AnyAsync(t => t.Id == teacherId, cancellationToken);
        if (!teacherExists)
            return OperationResult.Fail("TEACHER_NOT_FOUND", "Преподаватель не найден");

        var disciplineExists = await _db.Set<DisciplineEntity>().AnyAsync(d => d.Id == disciplineId, cancellationToken);
        if (!disciplineExists)
            return OperationResult.Fail("DISCIPLINE_NOT_FOUND", "Дисциплина не найдена");

        var roomExists = await _db.Set<RoomEntity>().AnyAsync(r => r.Id == roomId, cancellationToken);
        if (!roomExists)
            return OperationResult.Fail("ROOM_NOT_FOUND", "Аудитория не найдена");

        return OperationResult.Ok();
    }
}
