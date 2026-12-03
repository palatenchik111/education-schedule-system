using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.UnitTests;

/// <summary>
/// Модульные тесты для ConflictCheckService.
/// </summary>
public class ConflictCheckServiceTests
{
    [Fact]
    public async Task CheckAsync_WithBusyRoom_ReturnsRoomConflict()
    {
        // Arrange - подготовка данных
        var logger = NullLogger<ConflictCheckService>.Instance;
        var service = new ConflictCheckService(logger);
        var busyRoomId = Guid.Parse("3c4d5e6f-3333-4444-5555-666677778888");

        var request = new CheckConflictRequest(
            LessonId: null,
            GroupId: Guid.NewGuid(),
            TeacherId: Guid.NewGuid(),
            RoomId: busyRoomId,
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0),
            EndTime: new TimeOnly(10, 30));

        // Act - выполнение действия
        var result = await service.CheckAsync(request);

        // Assert - проверка результата
        Assert.False(result.Success);
        Assert.Equal("ROOM_CONFLICT", result.ErrorCode);
        Assert.Single(result.Conflicts);
        Assert.Equal("Room", result.Conflicts[0].Type);
    }

    // Регрессионный тест для Дефекта 1
    [Fact]
    public async Task CheckAsync_WithInvalidTimeRange_ReturnsInvalidTimeRange()
    {
        // Arrange
        var logger = NullLogger<ConflictCheckService>.Instance;
        var service = new ConflictCheckService(logger);

        var request = new CheckConflictRequest(
            LessonId: null,
            GroupId: Guid.NewGuid(),
            TeacherId: Guid.NewGuid(),
            RoomId: Guid.NewGuid(),
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(10, 30),
            EndTime: new TimeOnly(9, 0));

        // Act
        var result = await service.CheckAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("INVALID_TIME_RANGE", result.ErrorCode);
        Assert.Single(result.Conflicts);
        Assert.Equal("InvalidTimeRange", result.Conflicts[0].Type);
    }

    [Fact]
    public async Task CheckAsync_WithFreeRoom_ReturnsSuccess()
    {
        // Arrange
        var logger = NullLogger<ConflictCheckService>.Instance;
        var service = new ConflictCheckService(logger);

        var request = new CheckConflictRequest(
            LessonId: null,
            GroupId: Guid.NewGuid(),
            TeacherId: Guid.NewGuid(),
            RoomId: Guid.NewGuid(),
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0),
            EndTime: new TimeOnly(10, 30));

        // Act
        var result = await service.CheckAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Null(result.ErrorCode);
        Assert.Empty(result.Conflicts);
    }

    [Fact]
    public async Task CheckAsync_WithNullRequest_ThrowsArgumentNullException()
    {
        // Arrange
        var logger = NullLogger<ConflictCheckService>.Instance;
        var service = new ConflictCheckService(logger);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => service.CheckAsync(null!));
    }
}
