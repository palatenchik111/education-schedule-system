namespace ElectronicSchedule.Contracts;

/// <summary>
/// Результат проверки конфликтов.
/// </summary>
public record ConflictCheckResult(
    bool Success,
    string? ErrorCode,
    IReadOnlyList<ConflictDto> Conflicts);

public record ConflictDto(
    string Type,
    Guid? ConflictingLessonId,
    string Description);
