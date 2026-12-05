using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ElectronicSchedule.IntegrationTests;

public class PerformanceTests
{
    private class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }
        public DbSet<LessonEntity> Lessons { get; set; }
    }

    [Fact]
    public async Task PerformanceTest_MultipleCalls_ShouldBeLinear()
    {
        var dbOptions = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new TestDbContext(dbOptions);

        var services = new ServiceCollection();
        services.AddSingleton<DbContext>(db);
        services.AddSingleton<ILoggerFactory, NullLoggerFactory>();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddSingleton<IConflictCheckService, ConflictCheckService>();

        var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IConflictCheckService>();

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        for (int i = 0; i < 1000; i++)
        {
            var request = new CheckConflictRequest(
                LessonId: null, GroupId: Guid.NewGuid(), TeacherId: Guid.NewGuid(), RoomId: Guid.NewGuid(),
                Date: DateOnly.FromDateTime(DateTime.Today),
                StartTime: new TimeOnly(9, 0), EndTime: new TimeOnly(10, 30));

            await service.CheckAsync(request);
        }

        stopwatch.Stop();
        Console.WriteLine($"Время выполнения 1000 вызовов: {stopwatch.ElapsedMilliseconds} мс");
        Assert.True(stopwatch.ElapsedMilliseconds < 5000);
    }
}
