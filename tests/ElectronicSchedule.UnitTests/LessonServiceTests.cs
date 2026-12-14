using ElectronicSchedule.Contracts;
using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ElectronicSchedule.UnitTests;

public class LessonServiceTests
{
    private readonly Mock<IConflictCheckService> _mockConflictService;
    private readonly Mock<IReferenceDataService> _mockReferenceService;
    private readonly Mock<ILogger<ElectronicSchedule.Schedule.LessonService>> _mockLogger;
    private readonly ApplicationDbContext _db;
    private readonly ElectronicSchedule.Schedule.LessonService _service;

    public LessonServiceTests()
    {
        _mockConflictService = new Mock<IConflictCheckService>();
        _mockReferenceService = new Mock<IReferenceDataService>();
        _mockLogger = new Mock<ILogger<ElectronicSchedule.Schedule.LessonService>>();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _db = new ApplicationDbContext(options);

        _service = new ElectronicSchedule.Schedule.LessonService(
            _db, _mockConflictService.Object, _mockReferenceService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task CreateLesson_NullRequest_ReturnsError()
    {
        var result = await _service.CreateLessonAsync(null!);
        Assert.False(result.Success);
        Assert.Equal("NULL_REQUEST", result.ErrorCode);
    }

    [Fact]
    public async Task CreateLesson_EmptyGroupId_ReturnsError()
    {
        var request = new CreateLessonRequest(
            Guid.Empty, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.Today),
            new TimeOnly(9, 0), new TimeOnly(10, 30), "Лекция");

        var result = await _service.CreateLessonAsync(request);
        Assert.False(result.Success);
        Assert.Equal("INVALID_GROUP", result.ErrorCode);
    }

    [Fact]
    public async Task CreateLesson_InvalidLessonType_ReturnsError()
    {
        var request = new CreateLessonRequest(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.Today),
            new TimeOnly(9, 0), new TimeOnly(10, 30), "Семинар");

        var result = await _service.CreateLessonAsync(request);
        Assert.False(result.Success);
        Assert.Equal("INVALID_LESSON_TYPE", result.ErrorCode);
    }

    [Fact]
    public async Task CreateLesson_StartTimeAfterEndTime_ReturnsError()
    {
        var request = new CreateLessonRequest(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.Today),
            new TimeOnly(11, 0), new TimeOnly(9, 0), "Лекция");

        var result = await _service.CreateLessonAsync(request);
        Assert.False(result.Success);
        Assert.Equal("INVALID_TIME_RANGE", result.ErrorCode);
    }

    [Fact]
    public async Task UpdateLesson_PublishedLesson_ReturnsError()
    {
        var lessonId = Guid.NewGuid();
        _db.Set<LessonEntity>().Add(new LessonEntity
        {
            Id = lessonId,
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            LessonType = "Лекция",
            Status = "Published"
        });
        await _db.SaveChangesAsync();

        var request = new CreateLessonRequest(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.Today),
            new TimeOnly(11, 0), new TimeOnly(12, 30), "Лекция");

        var result = await _service.UpdateLessonAsync(lessonId, request);
        Assert.False(result.Success);
        Assert.Equal("CANNOT_EDIT_PUBLISHED", result.ErrorCode);
    }

    [Fact]
    public async Task PublishLesson_CancelledLesson_ReturnsError()
    {
        var lessonId = Guid.NewGuid();
        _db.Set<LessonEntity>().Add(new LessonEntity
        {
            Id = lessonId,
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            LessonType = "Лекция",
            Status = "Cancelled"
        });
        await _db.SaveChangesAsync();

        var result = await _service.PublishLessonAsync(lessonId);
        Assert.False(result.Success);
        Assert.Equal("CANNOT_PUBLISH_CANCELLED", result.ErrorCode);
    }

    [Fact]
    public async Task CancelLesson_AlreadyCancelled_ReturnsError()
    {
        var lessonId = Guid.NewGuid();
        _db.Set<LessonEntity>().Add(new LessonEntity
        {
            Id = lessonId,
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            LessonType = "Лекция",
            Status = "Cancelled"
        });
        await _db.SaveChangesAsync();

        var result = await _service.CancelLessonAsync(lessonId);
        Assert.False(result.Success);
        Assert.Equal("ALREADY_CANCELLED", result.ErrorCode);
    }

    [Fact]
    public async Task CreateLesson_ValidRequest_ReturnsSuccess()
    {
        _mockReferenceService.Setup(s => s.ValidateLessonReferencesAsync(
            It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(OperationResult.Ok());

        _mockConflictService.Setup(s => s.CheckConflictsAsync(
            It.IsAny<CheckConflictsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CheckConflictsResponse { HasConflicts = false });

        var request = new CreateLessonRequest(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.Today),
            new TimeOnly(9, 0), new TimeOnly(10, 30), "Лекция");

        var result = await _service.CreateLessonAsync(request);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }

    [Fact]
    public async Task PublishLesson_DraftLesson_ReturnsSuccess()
    {
        var lessonId = Guid.NewGuid();
        _db.Set<LessonEntity>().Add(new LessonEntity
        {
            Id = lessonId,
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            LessonType = "Лекция",
            Status = "Draft"
        });
        await _db.SaveChangesAsync();

        _mockConflictService.Setup(s => s.CheckConflictsAsync(
            It.IsAny<CheckConflictsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CheckConflictsResponse { HasConflicts = false });

        var result = await _service.PublishLessonAsync(lessonId);
        Assert.True(result.Success);
    }

    [Fact]
    public async Task CreateGroup_DuplicateName_ReturnsError()
    {
        var groupName = "TestGroup_" + Guid.NewGuid().ToString("N")[..8];
        _db.Set<GroupEntity>().Add(new GroupEntity { Id = Guid.NewGuid(), Name = groupName });
        await _db.SaveChangesAsync();

        var service = new ReferenceService(_db);

        var result = await service.CreateGroupAsync(groupName);
        Assert.False(result.Success);
        Assert.Equal("DUPLICATE_NAME", result.ErrorCode);
    }

    [Fact]
    public async Task DeleteGroup_WithReferences_ReturnsError()
    {
        var groupId = Guid.NewGuid();
        _db.Set<GroupEntity>().Add(new GroupEntity { Id = groupId, Name = "TestGroup_" + Guid.NewGuid().ToString("N")[..8] });
        _db.Set<LessonEntity>().Add(new LessonEntity
        {
            Id = Guid.NewGuid(),
            GroupId = groupId,
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            LessonType = "Лекция",
            Status = "Draft"
        });
        await _db.SaveChangesAsync();

        var service = new ReferenceService(_db);

        var result = await service.DeleteGroupAsync(groupId);
        Assert.False(result.Success);
        Assert.Equal("HAS_REFERENCES", result.ErrorCode);
    }
}
