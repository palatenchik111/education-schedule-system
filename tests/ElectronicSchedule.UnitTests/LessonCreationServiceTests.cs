using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.UnitTests;

public class LessonCreationServiceTests
{
    private class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }
        public DbSet<LessonEntity> Lessons { get; set; }
    }

    private static TestDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new TestDbContext(options);
    }

    [Fact]
    public async Task CreateLessonAsync_WithNullRequest_ThrowsArgumentNullException()
    {
        var db = CreateContext();
        var conflictService = new ConflictCheckService(db, NullLogger<ConflictCheckService>.Instance);
        var lessonService = new LessonCreationService(conflictService, NullLogger<LessonCreationService>.Instance);

        await Assert.ThrowsAsync<ArgumentNullException>(() => lessonService.CreateLessonAsync(null!));
    }

    [Fact]
    public async Task CreateLessonAsync_WithValidRequest_ReturnsTrue()
    {
        var db = CreateContext();
        var conflictService = new ConflictCheckService(db, NullLogger<ConflictCheckService>.Instance);
        var lessonService = new LessonCreationService(conflictService, NullLogger<LessonCreationService>.Instance);

        var request = new CreateLessonRequest(
            GroupId: Guid.NewGuid(), TeacherId: Guid.NewGuid(),
            DisciplineId: Guid.NewGuid(), RoomId: Guid.NewGuid(),
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0), EndTime: new TimeOnly(10, 30),
            LessonType: "Лекция");

        var result = await lessonService.CreateLessonAsync(request);
        Assert.True(result);
    }
}
