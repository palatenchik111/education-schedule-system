namespace ElectronicSchedule.Contracts;

/// <summary>
/// Запрос на создание занятия.
/// </summary>
public record CreateLessonRequest(
    Guid GroupId,
    Guid TeacherId,
    Guid DisciplineId,
    Guid RoomId,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string LessonType);
