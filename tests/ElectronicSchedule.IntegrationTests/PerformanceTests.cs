using ElectronicSchedule.Contracts;
using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.IntegrationTests;

public class PerformanceTests
{
    private static string GetConnectionString()
    {
        var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "127.0.0.1";
        var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "5344";
        var database = Environment.GetEnvironmentVariable("DB_NAME") ?? "ScheduleDb";
        var username = Environment.GetEnvironmentVariable("DB_USER") ?? "postgres";
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "postgres123";
        return $"Host={host};Port={port};Database={database};Username={username};Password={password}";
    }

    private ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(GetConnectionString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CheckConflicts_WithManyLessons_CompletesQuickly()
    {
        using var db = CreateDbContext();
        var service = new ConflictCheckService(db);

        var request = new CheckConflictsRequest
        {
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30)
        };

        var startTime = DateTime.UtcNow;
        var result = await service.CheckConflictsAsync(request);
        var elapsed = DateTime.UtcNow - startTime;

        Assert.False(result.HasConflicts);
        Assert.True(elapsed.TotalSeconds < 5, $"Проверка конфликтов заняла {elapsed.TotalSeconds} секунд");
    }

    [Fact]
    public async Task CheckConflicts_WithExistingLesson_ReturnsConflict()
    {
        using var db = CreateDbContext();
        var service = new ConflictCheckService(db);

        var date = DateOnly.FromDateTime(DateTime.Today);

        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "TestGroup_" + Guid.NewGuid().ToString("N")[..8] };
        var teacher = new TeacherEntity { Id = Guid.NewGuid(), FullName = "Test Teacher_" + Guid.NewGuid().ToString("N")[..8] };
        var discipline = new DisciplineEntity { Id = Guid.NewGuid(), Name = "Test Discipline_" + Guid.NewGuid().ToString("N")[..8] };
        var room = new RoomEntity { Id = Guid.NewGuid(), Number = "TestRoom_" + Guid.NewGuid().ToString("N")[..8] };

        db.Groups.Add(group);
        db.Teachers.Add(teacher);
        db.Disciplines.Add(discipline);
        db.Rooms.Add(room);
        await db.SaveChangesAsync();

        db.Lessons.Add(new LessonEntity
        {
            Id = Guid.NewGuid(),
            GroupId = group.Id,
            TeacherId = teacher.Id,
            DisciplineId = discipline.Id,
            RoomId = room.Id,
            Date = date,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            LessonType = "Лекция",
            Status = "Published"
        });
        await db.SaveChangesAsync();

        var request = new CheckConflictsRequest
        {
            GroupId = group.Id,
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = date,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30)
        };

        var result = await service.CheckConflictsAsync(request);

        Assert.True(result.HasConflicts);
        Assert.Contains(result.Conflicts, c => c.Type == "Group");
    }
}
