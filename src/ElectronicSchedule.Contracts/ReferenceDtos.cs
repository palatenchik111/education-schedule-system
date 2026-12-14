namespace ElectronicSchedule.Contracts;

public class GroupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class TeacherDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
}

public class DisciplineDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class RoomDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
}
