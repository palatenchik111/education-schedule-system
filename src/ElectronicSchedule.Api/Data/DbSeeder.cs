using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Data;

public static class DbSeeder
{
    // Группы
    private static readonly Guid GroupIsp9 = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid GroupIsp7 = Guid.Parse("10000000-0000-0000-0000-000000000002");
    private static readonly Guid GroupPk3 = Guid.Parse("10000000-0000-0000-0000-000000000003");
    private static readonly Guid GroupIsp5 = Guid.Parse("10000000-0000-0000-0000-000000000004");
    private static readonly Guid GroupEk2 = Guid.Parse("10000000-0000-0000-0000-000000000005");

    // Преподаватели
    private static readonly Guid TeacherIvanov = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid TeacherPetrova = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid TeacherSidorov = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private static readonly Guid TeacherKuznecova = Guid.Parse("20000000-0000-0000-0000-000000000004");
    private static readonly Guid TeacherSmirnov = Guid.Parse("20000000-0000-0000-0000-000000000005");
    private static readonly Guid TeacherVolkova = Guid.Parse("20000000-0000-0000-0000-000000000006");

    // Аудитории
    private static readonly Guid Room101 = Guid.Parse("30000000-0000-0000-0000-000000000101");
    private static readonly Guid Room202 = Guid.Parse("30000000-0000-0000-0000-000000000202");
    private static readonly Guid Room301 = Guid.Parse("30000000-0000-0000-0000-000000000301");
    private static readonly Guid Room305 = Guid.Parse("30000000-0000-0000-0000-000000000305");
    private static readonly Guid Room404 = Guid.Parse("30000000-0000-0000-0000-000000000404");
    private static readonly Guid Room501 = Guid.Parse("30000000-0000-0000-0000-000000000501");

    // Дисциплины
    private static readonly Guid DisciplineProgramming = Guid.Parse("40000000-0000-0000-0000-000000000001");
    private static readonly Guid DisciplineDatabases = Guid.Parse("40000000-0000-0000-0000-000000000002");
    private static readonly Guid DisciplineMath = Guid.Parse("40000000-0000-0000-0000-000000000003");
    private static readonly Guid DisciplineEnglish = Guid.Parse("40000000-0000-0000-0000-000000000004");
    private static readonly Guid DisciplineTools = Guid.Parse("40000000-0000-0000-0000-000000000005");
    private static readonly Guid DisciplineWeb = Guid.Parse("40000000-0000-0000-0000-000000000006");
    private static readonly Guid DisciplineOs = Guid.Parse("40000000-0000-0000-0000-000000000007");

    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Groups.AnyAsync(cancellationToken)) return;

        db.Groups.AddRange(
            new GroupEntity { Id = GroupIsp9, Name = "ИСП-9" },
            new GroupEntity { Id = GroupIsp7, Name = "ИСП-7" },
            new GroupEntity { Id = GroupPk3, Name = "ПК-3" },
            new GroupEntity { Id = GroupIsp5, Name = "ИСП-5" },
            new GroupEntity { Id = GroupEk2, Name = "ЭК-2" });

        db.Teachers.AddRange(
            new TeacherEntity { Id = TeacherIvanov, FullName = "Иванов Иван Иванович" },
            new TeacherEntity { Id = TeacherPetrova, FullName = "Петрова Анна Сергеевна" },
            new TeacherEntity { Id = TeacherSidorov, FullName = "Сидоров Петр Николаевич" },
            new TeacherEntity { Id = TeacherKuznecova, FullName = "Кузнецова Мария Павловна" },
            new TeacherEntity { Id = TeacherSmirnov, FullName = "Смирнов Алексей Дмитриевич" },
            new TeacherEntity { Id = TeacherVolkova, FullName = "Волкова Елена Викторовна" });

        db.Rooms.AddRange(
            new RoomEntity { Id = Room101, Number = "101" },
            new RoomEntity { Id = Room202, Number = "202" },
            new RoomEntity { Id = Room301, Number = "301" },
            new RoomEntity { Id = Room305, Number = "305" },
            new RoomEntity { Id = Room404, Number = "404" },
            new RoomEntity { Id = Room501, Number = "501" });

        db.Disciplines.AddRange(
            new DisciplineEntity { Id = DisciplineProgramming, Name = "Программирование на C#" },
            new DisciplineEntity { Id = DisciplineDatabases, Name = "Базы данных" },
            new DisciplineEntity { Id = DisciplineMath, Name = "Высшая математика" },
            new DisciplineEntity { Id = DisciplineEnglish, Name = "Английский язык" },
            new DisciplineEntity { Id = DisciplineTools, Name = "Инструментальные средства разработки" },
            new DisciplineEntity { Id = DisciplineWeb, Name = "Веб-технологии" },
            new DisciplineEntity { Id = DisciplineOs, Name = "Операционные системы" });

        var today = DateOnly.FromDateTime(DateTime.Today);
        var monday = GetMondayOfCurrentWeek();

        var lessons = new List<LessonEntity>();

        // Занятия на прошедшие дни (понедельник, вторник)
        lessons.Add(CreateLesson(GroupIsp9, TeacherIvanov, DisciplineProgramming, Room301, monday, 9, 0, 10, 30, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupIsp9, TeacherIvanov, DisciplineProgramming, Room301, monday, 10, 45, 12, 15, "Практика", "Published"));
        lessons.Add(CreateLesson(GroupIsp7, TeacherPetrova, DisciplineDatabases, Room202, monday, 9, 0, 10, 30, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupPk3, TeacherKuznecova, DisciplineEnglish, Room101, monday, 12, 30, 14, 0, "Практика", "Published"));
        lessons.Add(CreateLesson(GroupIsp5, TeacherSmirnov, DisciplineWeb, Room404, monday, 14, 15, 15, 45, "Лекция", "Published"));

        lessons.Add(CreateLesson(GroupIsp9, TeacherSidorov, DisciplineMath, Room101, monday.AddDays(1), 9, 0, 10, 30, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupIsp9, TeacherPetrova, DisciplineDatabases, Room305, monday.AddDays(1), 10, 45, 12, 15, "Лабораторная", "Published"));
        lessons.Add(CreateLesson(GroupIsp7, TeacherIvanov, DisciplineTools, Room301, monday.AddDays(1), 12, 30, 14, 0, "Практика", "Published"));
        lessons.Add(CreateLesson(GroupEk2, TeacherVolkova, DisciplineOs, Room501, monday.AddDays(1), 9, 0, 10, 30, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupIsp5, TeacherSmirnov, DisciplineWeb, Room404, monday.AddDays(1), 14, 15, 15, 45, "Практика", "Cancelled"));

        // Занятия на сегодня и ближайшие дни
        lessons.Add(CreateLesson(GroupIsp9, TeacherKuznecova, DisciplineEnglish, Room101, today, 9, 0, 10, 30, "Практика", "Published"));
        lessons.Add(CreateLesson(GroupIsp7, TeacherSidorov, DisciplineMath, Room202, today, 10, 45, 12, 15, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupPk3, TeacherIvanov, DisciplineProgramming, Room301, today, 12, 30, 14, 0, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupIsp5, TeacherVolkova, DisciplineOs, Room501, today, 14, 15, 15, 45, "Лабораторная", "Published"));

        lessons.Add(CreateLesson(GroupIsp9, TeacherIvanov, DisciplineTools, Room305, today.AddDays(1), 9, 0, 10, 30, "Практика", "Published"));
        lessons.Add(CreateLesson(GroupIsp7, TeacherPetrova, DisciplineDatabases, Room202, today.AddDays(1), 10, 45, 12, 15, "Лабораторная", "Published"));
        lessons.Add(CreateLesson(GroupPk3, TeacherSidorov, DisciplineMath, Room101, today.AddDays(1), 12, 30, 14, 0, "Лекция", "Draft"));
        lessons.Add(CreateLesson(GroupEk2, TeacherKuznecova, DisciplineEnglish, Room101, today.AddDays(1), 9, 0, 10, 30, "Практика", "Published"));

        // Занятия на будущие дни
        lessons.Add(CreateLesson(GroupIsp9, TeacherPetrova, DisciplineDatabases, Room305, today.AddDays(3), 9, 0, 10, 30, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupIsp7, TeacherKuznecova, DisciplineEnglish, Room101, today.AddDays(3), 10, 45, 12, 15, "Практика", "Published"));
        lessons.Add(CreateLesson(GroupIsp9, TeacherSidorov, DisciplineMath, Room202, today.AddDays(3), 12, 30, 14, 0, "Лекция", "Cancelled"));
        lessons.Add(CreateLesson(GroupIsp5, TeacherSmirnov, DisciplineWeb, Room404, today.AddDays(3), 14, 15, 15, 45, "Лекция", "Draft"));
        lessons.Add(CreateLesson(GroupEk2, TeacherVolkova, DisciplineOs, Room501, today.AddDays(3), 9, 0, 10, 30, "Лабораторная", "Published"));

        lessons.Add(CreateLesson(GroupIsp9, TeacherIvanov, DisciplineProgramming, Room301, today.AddDays(5), 9, 0, 10, 30, "Лекция", "Draft"));
        lessons.Add(CreateLesson(GroupIsp7, TeacherPetrova, DisciplineDatabases, Room202, today.AddDays(5), 10, 45, 12, 15, "Лекция", "Published"));
        lessons.Add(CreateLesson(GroupPk3, TeacherKuznecova, DisciplineEnglish, Room101, today.AddDays(5), 12, 30, 14, 0, "Практика", "Published"));
        lessons.Add(CreateLesson(GroupIsp5, TeacherVolkova, DisciplineOs, Room501, today.AddDays(5), 14, 15, 15, 45, "Лекция", "Cancelled"));

        db.Lessons.AddRange(lessons);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static LessonEntity CreateLesson(Guid groupId, Guid teacherId, Guid disciplineId, Guid roomId, DateOnly date, int startHour, int startMinute, int endHour, int endMinute, string lessonType, string status)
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

    private static DateOnly GetMondayOfCurrentWeek()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
        return today.AddDays(-daysSinceMonday);
    }
}
