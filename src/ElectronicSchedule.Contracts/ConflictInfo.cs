namespace ElectronicSchedule.Contracts;

public class ConflictInfo
{
    public string Type { get; set; } = string.Empty;
    public Guid ConflictingLessonId { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class CheckConflictsResponse
{
    public bool HasConflicts { get; set; }
    public List<ConflictInfo> Conflicts { get; set; } = new();
}
