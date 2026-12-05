using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.UnitTests;

public class ConflictCheckServiceTests
{
    // Тестовый контекст, который знает о LessonEntity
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
    public async Task CheckAsync_WithInvalidTimeRange_ReturnsInvalidTimeRange()
    {
        var db = CreateContext();
        var service = new ConflictCheckService(db, NullLogger<ConflictCheckService>.Instance);

        var request = new CheckConflictRequest(
            LessonId: null, GroupId: Guid.NewGuid(), TeacherId: Guid.NewGuid(), RoomId: Guid.NewGuid(),
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(10, 30), EndTime: new TimeOnly(9, 0));

        var result = await service.CheckAsync(request);

        Assert.False(result.Success);
        Assert.Equal(ConflictErrorCodes.InvalidTimeRange, result.ErrorCode);
    }

    [Fact]
    public async Task CheckAsync_WithFreeRoom_ReturnsSuccess()
    {
        var db = CreateContext();
        var service = new ConflictCheckService(db, NullLogger<ConflictCheckService>.Instance);

        var request = new CheckConflictRequest(
            LessonId: null, GroupId: Guid.NewGuid(), TeacherId: Guid.NewGuid(), RoomId: Guid.NewGuid(),
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0), EndTime: new TimeOnly(10, 30));

        var result = await service.CheckAsync(request);

        Assert.True(result.Success);
        Assert.Null(result.ErrorCode);
        Assert.Empty(result.Conflicts);
    }

    [Fact]
    public async Task CheckAsync_WithBusyRoom_ReturnsRoomConflict()
    {
        var db = CreateContext();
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

        var service = new ConflictCheckService(db, NullLogger<ConflictCheckService>.Instance);

        var request = new CheckConflictRequest(
            LessonId: null, GroupId: Guid.NewGuid(), TeacherId: Guid.NewGuid(), RoomId: roomId,
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 30), EndTime: new TimeOnly(11, 0));

        var result = await service.CheckAsync(request);

        Assert.False(result.Success);
        Assert.Equal(ConflictErrorCodes.RoomConflict, result.ErrorCode);
        Assert.Single(result.Conflicts);
        Assert.Equal("Room", result.Conflicts[0].Type);
    }

    [Fact]
    public async Task CheckAsync_WithNullRequest_ThrowsArgumentNullException()
    {
        var db = CreateContext();
        var service = new ConflictCheckService(db, NullLogger<ConflictCheckService>.Instance);
        await Assert.ThrowsAsync<ArgumentNullException>(() => service.CheckAsync(null!));
    }
}
