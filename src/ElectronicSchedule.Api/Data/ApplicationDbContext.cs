using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Таблицы базы данных
    public DbSet<LessonEntity> Lessons { get; set; }
    public DbSet<GroupEntity> Groups { get; set; }
    public DbSet<TeacherEntity> Teachers { get; set; }
    public DbSet<RoomEntity> Rooms { get; set; }
    public DbSet<DisciplineEntity> Disciplines { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка индексов для ускорения поиска
        modelBuilder.Entity<LessonEntity>()
            .HasIndex(l => new { l.Date, l.RoomId });

        modelBuilder.Entity<LessonEntity>()
            .HasIndex(l => new { l.Date, l.TeacherId });

        modelBuilder.Entity<LessonEntity>()
            .HasIndex(l => new { l.Date, l.GroupId });
    }
}

// Простые классы-сущности
public class LessonEntity
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public Guid TeacherId { get; set; }
    public Guid DisciplineId { get; set; }
    public Guid RoomId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string LessonType { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft"; // Draft, Published, Cancelled
}

public class GroupEntity { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; }
public class TeacherEntity { public Guid Id { get; set; } public string FullName { get; set; } = string.Empty; }
public class RoomEntity { public Guid Id { get; set; } public string Number { get; set; } = string.Empty; }
public class DisciplineEntity { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; }
