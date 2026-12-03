namespace ElectronicSchedule.Contracts;

/// <summary>
/// Контракт для проверки конфликтов расписания.
/// </summary>
public interface IConflictCheckService
{
    Task<ConflictCheckResult> CheckAsync(
        CheckConflictRequest request,
        CancellationToken cancellationToken = default);
}
