using ElectronicSchedule.Contracts;

namespace ElectronicSchedule.Contracts;

public interface IReferenceDataService
{
    Task<OperationResult> ValidateLessonReferencesAsync(
        Guid groupId,
        Guid teacherId,
        Guid disciplineId,
        Guid roomId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> CreateGroupAsync(string name, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateGroupAsync(Guid id, string name, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteGroupAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult> CreateTeacherAsync(string fullName, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateTeacherAsync(Guid id, string fullName, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteTeacherAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult> CreateDisciplineAsync(string name, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateDisciplineAsync(Guid id, string name, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteDisciplineAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult> CreateRoomAsync(string number, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateRoomAsync(Guid id, string number, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteRoomAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IEnumerable<GroupDto>> GetGroupsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TeacherDto>> GetTeachersAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<DisciplineDto>> GetDisciplinesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<RoomDto>> GetRoomsAsync(CancellationToken cancellationToken = default);
}
