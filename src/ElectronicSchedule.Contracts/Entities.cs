namespace ElectronicSchedule.Contracts;

/// <summary>
/// Сущность занятия для хранения в базе данных.
/// </summary>
public class LessonEntity
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public Guid TeacherId { get; set; }
    public Guid DisciplineId { get; set; }
    public Guid RoomId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string LessonType { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}

/// <summary>
/// Сущность учебной группы.
/// </summary>
public class GroupEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Сущность преподавателя.
/// </summary>
public class TeacherEntity
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
}

/// <summary>
/// Сущность аудитории.
/// </summary>
public class RoomEntity
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
}

/// <summary>
/// Сущность дисциплины.
/// </summary>
public class DisciplineEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
