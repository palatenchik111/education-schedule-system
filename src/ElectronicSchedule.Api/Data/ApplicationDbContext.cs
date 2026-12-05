using ElectronicSchedule.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<LessonEntity> Lessons { get; set; }
    public DbSet<GroupEntity> Groups { get; set; }
    public DbSet<TeacherEntity> Teachers { get; set; }
    public DbSet<RoomEntity> Rooms { get; set; }
    public DbSet<DisciplineEntity> Disciplines { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LessonEntity>().HasIndex(l => new { l.Date, l.RoomId });
        modelBuilder.Entity<LessonEntity>().HasIndex(l => new { l.Date, l.TeacherId });
        modelBuilder.Entity<LessonEntity>().HasIndex(l => new { l.Date, l.GroupId });
    }
}
