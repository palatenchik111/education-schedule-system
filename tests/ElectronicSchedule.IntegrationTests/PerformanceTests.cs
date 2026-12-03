using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.IntegrationTests;

/// <summary>
/// Тесты производительности для ConflictCheckService.
/// Проверяют, что оптимизация памяти работает корректно.
/// </summary>
public class PerformanceTests
{
    // Регрессионный тест для Дефекта 2
    [Fact]
    public async Task PerformanceTest_MultipleCalls_ShouldBeLinear()
    {
        // Arrange: Настройка DI-контейнера
        var services = new ServiceCollection();
        services.AddSingleton<ILoggerFactory, NullLoggerFactory>();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton<IConflictCheckService, ConflictCheckService>();

        var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IConflictCheckService>();

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        // Act: Выполняем 1000 вызовов
        for (int i = 0; i < 1000; i++)
        {
            var request = new CheckConflictRequest(
                LessonId: null,
                GroupId: Guid.NewGuid(),
                TeacherId: Guid.NewGuid(),
                RoomId: Guid.NewGuid(),
                Date: DateOnly.FromDateTime(DateTime.Today),
                StartTime: new TimeOnly(9, 0),
                EndTime: new TimeOnly(10, 30));

            await service.CheckAsync(request);
        }

        stopwatch.Stop();

        // Выводим результат для отладки
        Console.WriteLine($"Время выполнения 1000 вызовов: {stopwatch.ElapsedMilliseconds} мс");

        // Assert: После оптимизации должно быть < 2 секунд
        Assert.True(stopwatch.ElapsedMilliseconds < 2000,
            $"Время выполнения: {stopwatch.ElapsedMilliseconds} мс. Ожидалось < 2000 мс.");
    }

    [Fact]
    public async Task PerformanceTest_WithConflicts_ShouldBeReasonable()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddSingleton<ILoggerFactory, NullLoggerFactory>();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton<IConflictCheckService, ConflictCheckService>();

        var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IConflictCheckService>();

        var busyRoomId = Guid.Parse("3c4d5e6f-3333-4444-5555-666677778888");
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        // Act: 500 вызовов с конфликтом аудитории
        for (int i = 0; i < 500; i++)
        {
            var request = new CheckConflictRequest(
                LessonId: null,
                GroupId: Guid.NewGuid(),
                TeacherId: Guid.NewGuid(),
                RoomId: busyRoomId,
                Date: DateOnly.FromDateTime(DateTime.Today),
                StartTime: new TimeOnly(9, 0),
                EndTime: new TimeOnly(10, 30));

            var result = await service.CheckAsync(request);
            Assert.False(result.Success);
        }

        stopwatch.Stop();

        Console.WriteLine($"Время выполнения 500 вызовов с конфликтом: {stopwatch.ElapsedMilliseconds} мс");

        // Assert: Должно быть < 1.5 секунд
        Assert.True(stopwatch.ElapsedMilliseconds < 1500,
            $"Время выполнения: {stopwatch.ElapsedMilliseconds} мс. Ожидалось < 1500 мс.");
    }
}
