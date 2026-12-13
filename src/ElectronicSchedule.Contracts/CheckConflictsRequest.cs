namespace ElectronicSchedule.Contracts;

public class CheckConflictsRequest
{
    public Guid? Id { get; set; }
    public Guid GroupId { get; set; }
    public Guid TeacherId { get; set; }
    public Guid DisciplineId { get; set; }
    public Guid RoomId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
