namespace ElectronicSchedule.Contracts;

/// <summary>
/// DTO для отображения занятия в списке расписания.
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
