namespace ElectronicSchedule.Api.Models;

/// <summary>
/// Представление занятия для отображения в интерфейсе.
/// Содержит названия справочных сущностей вместо идентификаторов.
/// </summary>
public record LessonViewDto(
    Guid Id,
    string GroupName,
    string TeacherName,
    string DisciplineName,
    string RoomNumber,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string LessonType,
    string Status);
