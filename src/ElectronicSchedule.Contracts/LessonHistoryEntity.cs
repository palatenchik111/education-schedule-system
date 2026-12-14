namespace ElectronicSchedule.Contracts;

public class LessonHistoryEntity
{
    public Guid Id { get; set; }
    public Guid LessonId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string? OldStatus { get; set; }
    public string? NewStatus { get; set; }
    public string? ChangedBy { get; set; }
    public string? OldDate { get; set; }
    public string? NewDate { get; set; }
    public string? OldRoomId { get; set; }
    public string? NewRoomId { get; set; }
    public string? OldTeacherId { get; set; }
    public string? NewTeacherId { get; set; }
    public string? OldGroupId { get; set; }
    public string? NewGroupId { get; set; }
    public string? Comment { get; set; }
    public DateTime ChangedAt { get; set; }
}
