using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.UnitTests;

/// <summary>
/// Модульные тесты для LessonCreationService.
/// </summary>
public class LessonCreationServiceTests
{
    [Fact]
    public async Task CreateLessonAsync_WithNullRequest_ThrowsArgumentNullException()
    {
        // Arrange
        var conflictService = new ConflictCheckService(
            NullLogger<ConflictCheckService>.Instance);
        var lessonService = new LessonCreationService(
            conflictService,
            NullLogger<LessonCreationService>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => lessonService.CreateLessonAsync(null!));
    }

    [Fact]
    public async Task CreateLessonAsync_WithValidRequest_ReturnsTrue()
    {
        // Arrange
        var conflictService = new ConflictCheckService(
            NullLogger<ConflictCheckService>.Instance);
        var lessonService = new LessonCreationService(
            conflictService,
            NullLogger<LessonCreationService>.Instance);

        var request = new CreateLessonRequest(
            GroupId: Guid.NewGuid(),
            TeacherId: Guid.NewGuid(),
            DisciplineId: Guid.NewGuid(),
            RoomId: Guid.NewGuid(),
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0),
            EndTime: new TimeOnly(10, 30),
            LessonType: "Лекция");

        // Act
        var result = await lessonService.CreateLessonAsync(request);

        // Assert
        Assert.True(result);
    }
}
