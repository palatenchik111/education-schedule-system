using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Data;

/// <summary>
/// Наполнение базы данных демонстрационными данными.
/// </summary>
public static class DbSeeder
{
    // Фиксированные идентификаторы справочников для стабильности ссылок
    private static readonly Guid GroupIsp9 = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid GroupIsp7 = Guid.Parse("10000000-0000-0000-0000-000000000002");
    private static readonly Guid GroupPk3 = Guid.Parse("10000000-0000-0000-0000-000000000003");

    private static readonly Guid TeacherIvanov = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid TeacherPetrova = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid TeacherSidorov = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private static readonly Guid TeacherKuznecova = Guid.Parse("20000000-0000-0000-0000-000000000004");

    private static readonly Guid Room101 = Guid.Parse("30000000-0000-0000-0000-000000000101");
    private static readonly Guid Room202 = Guid.Parse("30000000-0000-0000-0000-000000000202");
    private static readonly Guid Room301 = Guid.Parse("30000000-0000-0000-0000-000000000301");
    private static readonly Guid Room305 = Guid.Parse("30000000-0000-0000-0000-000000000305");

    private static readonly Guid DisciplineProgramming = Guid.Parse("40000000-0000-0000-0000-000000000001");
    private static readonly Guid DisciplineDatabases = Guid.Parse("40000000-0000-0000-0000-000000000002");
    private static readonly Guid DisciplineMath = Guid.Parse("40000000-0000-0000-0000-000000000003");
    private static readonly Guid DisciplineEnglish = Guid.Parse("40000000-0000-0000-0000-000000000004");
    private static readonly Guid DisciplineTools = Guid.Parse("40000000-0000-0000-0000-000000000005");

    /// <summary>
    /// Наполняет базу демонстрационными данными, если она пуста.
    /// </summary>
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        // Если данные уже есть, повторно не наполняем
        if (await db.Groups.AnyAsync(cancellationToken))
        {
            return;
        }

        // Справочник учебных групп
        db.Groups.AddRange(
            new GroupEntity { Id = GroupIsp9, Name = "ИСП-9" },
            new GroupEntity { Id = GroupIsp7, Name = "ИСП-7" },
            new GroupEntity { Id = GroupPk3, Name = "ПК-3" });

        // Справочник преподавателей
        db.Teachers.AddRange(
            new TeacherEntity { Id = TeacherIvanov, FullName = "Иванов Иван Иванович" },
            new TeacherEntity { Id = TeacherPetrova, FullName = "Петрова Анна Сергеевна" },
            new TeacherEntity { Id = TeacherSidorov, FullName = "Сидоров Петр Николаевич" },
            new TeacherEntity { Id = TeacherKuznecova, FullName = "Кузнецова Мария Павловна" });

        // Справочник аудиторий
        db.Rooms.AddRange(
            new RoomEntity { Id = Room101, Number = "101" },
            new RoomEntity { Id = Room202, Number = "202" },
            new RoomEntity { Id = Room301, Number = "301" },
            new RoomEntity { Id = Room305, Number = "305" });

        // Справочник дисциплин
        db.Disciplines.AddRange(
            new DisciplineEntity { Id = DisciplineProgramming, Name = "Программирование на C#" },
            new DisciplineEntity { Id = DisciplineDatabases, Name = "Базы данных" },
            new DisciplineEntity { Id = DisciplineMath, Name = "Высшая математика" },
            new DisciplineEntity { Id = DisciplineEnglish, Name = "Английский язык" },
            new DisciplineEntity { Id = DisciplineTools, Name = "Инструментальные средства разработки" });

        //Понедельник текущей недели
        var monday = GetMondayOfCurrentWeek();

        // Расписание занятий
        db.Lessons.AddRange(
            // Понедельник
            CreateLesson(GroupIsp9, TeacherIvanov, DisciplineProgramming, Room301, monday, 9, 0, 10, 30, "Лекция", "Published"),
            CreateLesson(GroupIsp9, TeacherIvanov, DisciplineProgramming, Room301, monday, 10, 45, 12, 15, "Практика", "Published"),
            CreateLesson(GroupIsp7, TeacherPetrova, DisciplineDatabases, Room202, monday, 9, 0, 10, 30, "Лекция", "Published"),
            CreateLesson(GroupPk3, TeacherKuznecova, DisciplineEnglish, Room101, monday, 12, 30, 14, 0, "Практика", "Published"),

            // Вторник
            CreateLesson(GroupIsp9, TeacherSidorov, DisciplineMath, Room101, monday.AddDays(1), 9, 0, 10, 30, "Лекция", "Published"),
            CreateLesson(GroupIsp9, TeacherPetrova, DisciplineDatabases, Room305, monday.AddDays(1), 10, 45, 12, 15, "Лабораторная", "Published"),
            CreateLesson(GroupIsp7, TeacherIvanov, DisciplineTools, Room301, monday.AddDays(1), 12, 30, 14, 0, "Практика", "Published"),

            // Среда
            CreateLesson(GroupIsp9, TeacherKuznecova, DisciplineEnglish, Room101, monday.AddDays(2), 9, 0, 10, 30, "Практика", "Published"),
            CreateLesson(GroupIsp7, TeacherSidorov, DisciplineMath, Room202, monday.AddDays(2), 10, 45, 12, 15, "Лекция", "Published"),
            CreateLesson(GroupPk3, TeacherIvanov, DisciplineProgramming, Room301, monday.AddDays(2), 12, 30, 14, 0, "Лекция", "Published"),

            // Четверг
            CreateLesson(GroupIsp9, TeacherIvanov, DisciplineTools, Room305, monday.AddDays(3), 9, 0, 10, 30, "Практика", "Published"),
            CreateLesson(GroupIsp7, TeacherPetrova, DisciplineDatabases, Room202, monday.AddDays(3), 10, 45, 12, 15, "Лабораторная", "Published"),
            // Черновик: занятие еще не опубликовано
            CreateLesson(GroupPk3, TeacherSidorov, DisciplineMath, Room101, monday.AddDays(3), 12, 30, 14, 0, "Лекция", "Draft"),

            // Пятница
            CreateLesson(GroupIsp9, TeacherPetrova, DisciplineDatabases, Room305, monday.AddDays(4), 9, 0, 10, 30, "Экзамен", "Published"),
            CreateLesson(GroupIsp7, TeacherKuznecova, DisciplineEnglish, Room101, monday.AddDays(4), 10, 45, 12, 15, "Практика", "Published"),
            // Отмененное занятие для демонстрации статуса
            CreateLesson(GroupIsp9, TeacherSidorov, DisciplineMath, Room202, monday.AddDays(4), 12, 30, 14, 0, "Лекция", "Cancelled"));

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Создает сущность занятия с заданными параметрами.
    /// </summary>
    private static LessonEntity CreateLesson(
        Guid groupId,
        Guid teacherId,
        Guid disciplineId,
        Guid roomId,
        DateOnly date,
        int startHour,
        int startMinute,
        int endHour,
        int endMinute,
        string lessonType,
        string status)
    {
        return new LessonEntity
        {
            Id = Guid.NewGuid(),
            GroupId = groupId,
            TeacherId = teacherId,
            DisciplineId = disciplineId,
            RoomId = roomId,
            Date = date,
            StartTime = new TimeOnly(startHour, startMinute),
            EndTime = new TimeOnly(endHour, endMinute),
            LessonType = lessonType,
            Status = status
        };
    }

    /// <summary>
    /// Возвращает дату понедельника текущей недели.
    /// </summary>
    private static DateOnly GetMondayOfCurrentWeek()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
        return today.AddDays(-daysSinceMonday);
    }
}
