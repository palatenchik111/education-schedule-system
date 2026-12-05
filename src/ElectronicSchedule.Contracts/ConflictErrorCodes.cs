namespace ElectronicSchedule.Contracts;

/// <summary>
/// Коды ошибок проверки конфликтов.
/// </summary>
public static class ConflictErrorCodes
{
    public const string InvalidTimeRange = "INVALID_TIME_RANGE";
    public const string RoomConflict = "ROOM_CONFLICT";
    public const string TeacherConflict = "TEACHER_CONFLICT";
    public const string GroupConflict = "GROUP_CONFLICT";
}
