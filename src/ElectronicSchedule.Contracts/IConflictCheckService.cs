using ElectronicSchedule.Contracts;

namespace ElectronicSchedule.Conflicts;

public interface IConflictCheckService
{
    Task<CheckConflictsResponse> CheckConflictsAsync(CheckConflictsRequest request, CancellationToken cancellationToken = default);
}
