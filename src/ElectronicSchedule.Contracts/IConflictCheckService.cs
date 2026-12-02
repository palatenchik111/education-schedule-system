namespace ElectronicSchedule.Contracts;

public interface IConflictCheckService
{
    Task<ConflictCheckResult> CheckAsync(CheckConflictRequest request, CancellationToken cancellationToken = default);
}
