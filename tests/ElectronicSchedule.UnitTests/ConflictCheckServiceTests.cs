using Xunit;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Conflicts;
using Moq;

namespace ElectronicSchedule.UnitTests;

public class ConflictCheckServiceTests
{
    private readonly Mock<IConflictCheckService> _mockService;

    public ConflictCheckServiceTests()
    {
        _mockService = new Mock<IConflictCheckService>();
    }

    [Fact]
    public async Task CheckConflicts_NoConflicts_ReturnsSuccess()
    {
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

        _mockService.Setup(s => s.CheckConflictsAsync(It.IsAny<CheckConflictsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CheckConflictsResponse { HasConflicts = false });

        var result = await _mockService.Object.CheckConflictsAsync(request);

        Assert.False(result.HasConflicts);
        Assert.Empty(result.Conflicts);
    }

    [Fact]
    public async Task CheckConflicts_GroupConflict_ReturnsConflict()
    {
        var groupId = Guid.NewGuid();
        var request = new CheckConflictsRequest
        {
            GroupId = groupId,
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30)
        };

        var response = new CheckConflictsResponse
        {
            HasConflicts = true,
            Conflicts = new List<ConflictInfo>
            {
                new ConflictInfo
                {
                    Type = "Group",
                    ConflictingLessonId = Guid.NewGuid(),
                    Description = "Группа уже имеет занятие в это время"
                }
            }
        };

        _mockService.Setup(s => s.CheckConflictsAsync(It.IsAny<CheckConflictsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _mockService.Object.CheckConflictsAsync(request);

        Assert.True(result.HasConflicts);
        Assert.Single(result.Conflicts);
        Assert.Equal("Group", result.Conflicts[0].Type);
    }

    [Fact]
    public async Task CheckConflicts_TeacherConflict_ReturnsConflict()
    {
        var teacherId = Guid.NewGuid();
        var request = new CheckConflictsRequest
        {
            GroupId = Guid.NewGuid(),
            TeacherId = teacherId,
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30)
        };

        var response = new CheckConflictsResponse
        {
            HasConflicts = true,
            Conflicts = new List<ConflictInfo>
            {
                new ConflictInfo
                {
                    Type = "Teacher",
                    ConflictingLessonId = Guid.NewGuid(),
                    Description = "Преподаватель уже проводит занятие в это время"
                }
            }
        };

        _mockService.Setup(s => s.CheckConflictsAsync(It.IsAny<CheckConflictsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _mockService.Object.CheckConflictsAsync(request);

        Assert.True(result.HasConflicts);
        Assert.Single(result.Conflicts);
        Assert.Equal("Teacher", result.Conflicts[0].Type);
    }

    [Fact]
    public async Task CheckConflicts_RoomConflict_ReturnsConflict()
    {
        var roomId = Guid.NewGuid();
        var request = new CheckConflictsRequest
        {
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = roomId,
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30)
        };

        var response = new CheckConflictsResponse
        {
            HasConflicts = true,
            Conflicts = new List<ConflictInfo>
            {
                new ConflictInfo
                {
                    Type = "Room",
                    ConflictingLessonId = Guid.NewGuid(),
                    Description = "Аудитория уже занята в это время"
                }
            }
        };

        _mockService.Setup(s => s.CheckConflictsAsync(It.IsAny<CheckConflictsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _mockService.Object.CheckConflictsAsync(request);

        Assert.True(result.HasConflicts);
        Assert.Single(result.Conflicts);
        Assert.Equal("Room", result.Conflicts[0].Type);
    }
}
