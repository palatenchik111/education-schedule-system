namespace ElectronicSchedule.Contracts;

/// <summary>
/// Запрос на проверку конфликтов.
/// </summary>
public record CheckConflictRequest(
    Guid? LessonId,           // null при создании, ID при редактировании
    Guid GroupId,             // Учебная группа
    Guid TeacherId,           // Преподаватель
    Guid RoomId,              // Аудитория
    DateOnly Date,            // Дата занятия
    TimeOnly StartTime,       // Начало
    TimeOnly EndTime);        // Конец
