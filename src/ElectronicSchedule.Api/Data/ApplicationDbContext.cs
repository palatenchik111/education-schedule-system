using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<GroupEntity> Groups { get; set; }
    public DbSet<TeacherEntity> Teachers { get; set; }
    public DbSet<DisciplineEntity> Disciplines { get; set; }
    public DbSet<RoomEntity> Rooms { get; set; }
    public DbSet<LessonEntity> Lessons { get; set; }
    public DbSet<LessonHistoryEntity> LessonHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Группа
        modelBuilder.Entity<GroupEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Преподаватель
        modelBuilder.Entity<TeacherEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
        });

        // Дисциплина
        modelBuilder.Entity<DisciplineEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Аудитория
        modelBuilder.Entity<RoomEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Number).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.Number).IsUnique();
        });

        // Занятие
        modelBuilder.Entity<LessonEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LessonType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);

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

            // Индексы для ускорения поиска и проверки конфликтов
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => e.GroupId);
            entity.HasIndex(e => e.TeacherId);
            entity.HasIndex(e => e.RoomId);
            entity.HasIndex(e => e.DisciplineId);
        });

        // История изменений
        modelBuilder.Entity<LessonHistoryEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ActionType).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.LessonId);
            entity.HasIndex(e => e.ChangedAt);
        });
    }
}
