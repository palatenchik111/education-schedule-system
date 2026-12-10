using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Data;

/// <summary>
/// Контекст базы данных приложения.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<LessonEntity> Lessons { get; set; }
    public DbSet<GroupEntity> Groups { get; set; }
    public DbSet<TeacherEntity> Teachers { get; set; }
    public DbSet<RoomEntity> Rooms { get; set; }
    public DbSet<DisciplineEntity> Disciplines { get; set; }
    public DbSet<LessonHistoryEntity> LessonHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LessonHistoryEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ActionType).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.LessonId);
            entity.HasIndex(e => e.ChangedAt);
        });

        modelBuilder.Entity<GroupEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<TeacherEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.FullName).IsUnique();
        });

        modelBuilder.Entity<DisciplineEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<RoomEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Number).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Number).IsUnique();
        });

        modelBuilder.Entity<LessonEntity>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Внешние ключи
            entity.HasOne<GroupEntity>()
                .WithMany()
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<TeacherEntity>()
                .WithMany()
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<DisciplineEntity>()
                .WithMany()
                .HasForeignKey(e => e.DisciplineId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<RoomEntity>()
                .WithMany()
                .HasForeignKey(e => e.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ограничения на поля
            entity.Property(e => e.LessonType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);

            // Индексы для ускорения запросов
            entity.HasIndex(e => new { e.Date, e.RoomId });
            entity.HasIndex(e => new { e.Date, e.TeacherId });
            entity.HasIndex(e => new { e.Date, e.GroupId });
            entity.HasIndex(e => e.Status);

            // Уникальное ограничение: одно занятие не может дублироваться
            entity.HasIndex(e => new { e.GroupId, e.TeacherId, e.RoomId, e.Date, e.StartTime, e.EndTime })
                .IsUnique();
        });
    }
}
