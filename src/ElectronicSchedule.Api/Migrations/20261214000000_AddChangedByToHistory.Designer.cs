using System;
using ElectronicSchedule.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL;

#nullable disable

namespace ElectronicSchedule.Api.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261214000000_AddChangedByToHistory")]
    partial class AddChangedByToHistory
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            modelBuilder.UseIdentityByDefaultColumns();

            modelBuilder.Entity("ElectronicSchedule.Contracts.DisciplineEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
                b.HasKey("Id");
                b.HasIndex("Name").IsUnique();
                b.ToTable("Disciplines");
            });

            modelBuilder.Entity("ElectronicSchedule.Contracts.GroupEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<string>("Name").IsRequired().HasMaxLength(50).HasColumnType("character varying(50)");
                b.HasKey("Id");
                b.HasIndex("Name").IsUnique();
                b.ToTable("Groups");
            });

            modelBuilder.Entity("ElectronicSchedule.Contracts.LessonEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<DateOnly>("Date").HasColumnType("date");
                b.Property<Guid>("DisciplineId").HasColumnType("uuid");
                b.Property<TimeOnly>("EndTime").HasColumnType("time without time zone");
                b.Property<Guid>("GroupId").HasColumnType("uuid");
                b.Property<string>("LessonType").IsRequired().HasMaxLength(50).HasColumnType("character varying(50)");
                b.Property<Guid>("RoomId").HasColumnType("uuid");
                b.Property<TimeOnly>("StartTime").HasColumnType("time without time zone");
                b.Property<string>("Status").IsRequired().HasMaxLength(20).HasColumnType("character varying(20)");
                b.Property<Guid>("TeacherId").HasColumnType("uuid");
                b.HasKey("Id");
                b.HasIndex("Date");
                b.HasIndex("DisciplineId");
                b.HasIndex("GroupId");
                b.HasIndex("RoomId");
                b.HasIndex("TeacherId");
                b.ToTable("Lessons");
            });

            modelBuilder.Entity("ElectronicSchedule.Contracts.LessonHistoryEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<string>("ActionType").IsRequired().HasMaxLength(50).HasColumnType("character varying(50)");
                b.Property<string>("ChangedBy").HasMaxLength(100).HasColumnType("character varying(100)");
                b.Property<DateTime>("ChangedAt").HasColumnType("timestamp with time zone");
                b.Property<string>("Comment").HasColumnType("text");
                b.Property<Guid>("LessonId").HasColumnType("uuid");
                b.Property<string>("NewDate").HasColumnType("text");
                b.Property<string>("NewGroupId").HasColumnType("text");
                b.Property<string>("NewRoomId").HasColumnType("text");
                b.Property<string>("NewStatus").HasMaxLength(20).HasColumnType("character varying(20)");
                b.Property<string>("NewTeacherId").HasColumnType("text");
                b.Property<string>("OldDate").HasColumnType("text");
                b.Property<string>("OldGroupId").HasColumnType("text");
                b.Property<string>("OldRoomId").HasColumnType("text");
                b.Property<string>("OldStatus").HasMaxLength(20).HasColumnType("character varying(20)");
                b.Property<string>("OldTeacherId").HasColumnType("text");
                b.HasKey("Id");
                b.HasIndex("ChangedAt");
                b.HasIndex("LessonId");
                b.ToTable("LessonHistories");
            });

            modelBuilder.Entity("ElectronicSchedule.Contracts.RoomEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<string>("Number").IsRequired().HasMaxLength(20).HasColumnType("character varying(20)");
                b.HasKey("Id");
                b.HasIndex("Number").IsUnique();
                b.ToTable("Rooms");
            });

            modelBuilder.Entity("ElectronicSchedule.Contracts.TeacherEntity", b =>
            {
                b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                b.Property<string>("FullName").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
                b.HasKey("Id");
                b.ToTable("Teachers");
            });
        }
    }
}
