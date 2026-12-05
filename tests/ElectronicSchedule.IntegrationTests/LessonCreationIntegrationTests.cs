using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.IntegrationTests;

public class LessonCreationIntegrationTests
{
    private class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }
        public DbSet<LessonEntity> Lessons { get; set; }
    }

    [Fact]
    public async Task CreateLessonAsync_WithFreeRoom_ReturnsTrue()
    {
        var dbOptions = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new TestDbContext(dbOptions);

        var services = new ServiceCollection();
        services.AddSingleton<DbContext>(db);
        services.AddSingleton<ILoggerFactory, NullLoggerFactory>();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton<IConflictCheckService, ConflictCheckService>();
        services.AddSingleton<LessonCreationService>();

        var provider = services.BuildServiceProvider();
        var lessonService = provider.GetRequiredService<LessonCreationService>();

        var request = new CreateLessonRequest(
            GroupId: Guid.NewGuid(), TeacherId: Guid.NewGuid(),
            DisciplineId: Guid.NewGuid(), RoomId: Guid.NewGuid(),
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0), EndTime: new TimeOnly(10, 30),
            LessonType: "Лекция");

        var result = await lessonService.CreateLessonAsync(request);
        Assert.True(result);
    }

    [Fact]
    public async Task CreateLessonAsync_WithBusyRoom_ReturnsFalse()
    {
        var dbOptions = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new TestDbContext(dbOptions);

        var roomId = Guid.NewGuid();
        db.Lessons.Add(new LessonEntity
        {
            Id = Guid.NewGuid(),
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = roomId,
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            LessonType = "Лекция",
            Status = "Published"
        });
        await db.SaveChangesAsync();

        var services = new ServiceCollection();
        services.AddSingleton<DbContext>(db);
        services.AddSingleton<ILoggerFactory, NullLoggerFactory>();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton<IConflictCheckService, ConflictCheckService>();
        services.AddSingleton<LessonCreationService>();

        var provider = services.BuildServiceProvider();
        var lessonService = provider.GetRequiredService<LessonCreationService>();

        var request = new CreateLessonRequest(
            GroupId: Guid.NewGuid(), TeacherId: Guid.NewGuid(),
            DisciplineId: Guid.NewGuid(), RoomId: roomId,
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 30), EndTime: new TimeOnly(11, 0),
            LessonType: "Лекция");

        var result = await lessonService.CreateLessonAsync(request);
        Assert.False(result);
    }
}
