namespace ElectronicSchedule.Contracts;

public static class LessonStatus
{
    public const string Draft = "Draft";
    public const string Published = "Published";
    public const string Cancelled = "Cancelled";

    public static bool CanTransition(string from, string to)
    {
        var transitions = new Dictionary<string, HashSet<string>>
        {
            [Draft] = new HashSet<string> { Published, Cancelled },
            [Published] = new HashSet<string> { Cancelled },
            [Cancelled] = new HashSet<string> { Draft }
        };

        return transitions.TryGetValue(from, out var allowed) && allowed.Contains(to);
    }
}
