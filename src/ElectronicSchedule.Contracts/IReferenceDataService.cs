namespace ElectronicSchedule.Contracts;

/// <summary>
/// Интерфейс для работы со справочниками.
/// Реализуется в ReferenceModule.
/// </summary>
public interface IReferenceDataService
{
    Task<OperationResult> ValidateLessonReferencesAsync(
        Guid groupId, Guid teacherId, Guid disciplineId, Guid roomId,
        CancellationToken cancellationToken = default);
}
