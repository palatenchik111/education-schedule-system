using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.IntegrationTests;

/// <summary>
/// Интеграционные тесты взаимодействия Schedule и Conflicts модулей.
/// </summary>
public class LessonCreationIntegrationTests
{
    private readonly IServiceProvider _serviceProvider;

    public LessonCreationIntegrationTests()
    {
        var services = new ServiceCollection();

        services.AddSingleton<ILoggerFactory, NullLoggerFactory>();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton<IConflictCheckService, ConflictCheckService>();
        services.AddSingleton<LessonCreationService>();

        _serviceProvider = services.BuildServiceProvider();
    }

    [Fact]
    public async Task CreateLessonAsync_WithFreeRoom_ReturnsTrue()
    {
        // Arrange
        var lessonService = _serviceProvider.GetRequiredService<LessonCreationService>();
        var freeRoomId = Guid.NewGuid(); // Не совпадает с "занятой"

        var request = new CreateLessonRequest(
            GroupId: Guid.NewGuid(),
            TeacherId: Guid.NewGuid(),
            DisciplineId: Guid.NewGuid(),
            RoomId: freeRoomId,
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0),
            EndTime: new TimeOnly(10, 30),
            LessonType: "Лекция");

        // Act
        var result = await lessonService.CreateLessonAsync(request);

        // Assert — успешный сценарий
        Assert.True(result);
    }

    [Fact]
    public async Task CreateLessonAsync_WithBusyRoom_ReturnsFalse()
    {
        // Arrange
        var lessonService = _serviceProvider.GetRequiredService<LessonCreationService>();
        var busyRoomId = Guid.Parse("3c4d5e6f-3333-4444-5555-666677778888");

        var request = new CreateLessonRequest(
            GroupId: Guid.NewGuid(),
            TeacherId: Guid.NewGuid(),
            DisciplineId: Guid.NewGuid(),
            RoomId: busyRoomId,
            Date: DateOnly.FromDateTime(DateTime.Today),
            StartTime: new TimeOnly(9, 0),
            EndTime: new TimeOnly(10, 30),
            LessonType: "Лекция");

        // Act
        var result = await lessonService.CreateLessonAsync(request);

        // Assert — отрицательный сценарий
        Assert.False(result);
    }
}
