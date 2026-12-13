using ElectronicSchedule.Contracts;
using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Services;

public class ConflictCheckService : IConflictCheckService
{
    private readonly ApplicationDbContext _db;

    public ConflictCheckService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<CheckConflictsResponse> CheckConflictsAsync(CheckConflictsRequest request, CancellationToken cancellationToken = default)
    {
        var response = new CheckConflictsResponse();

        var conflictingLessons = await _db.Lessons
            .Where(l => l.Id != request.Id)
            .Where(l => l.Date == request.Date)
            .Where(l => l.Status != "Cancelled")
            .ToListAsync(cancellationToken);

        foreach (var lesson in conflictingLessons)
        {
            bool timeOverlaps = request.StartTime < lesson.EndTime && request.EndTime > lesson.StartTime;

            if (!timeOverlaps) continue;

            if (lesson.GroupId == request.GroupId)
            {
                response.Conflicts.Add(new ConflictInfo
                {
                    Type = "Group",
                    ConflictingLessonId = lesson.Id,
                    Description = "Группа уже имеет занятие в это время"
                });
            }

            if (lesson.TeacherId == request.TeacherId)
            {
                response.Conflicts.Add(new ConflictInfo
                {
                    Type = "Teacher",
                    ConflictingLessonId = lesson.Id,
                    Description = "Преподаватель уже проводит занятие в это время"
                });
            }

            if (lesson.RoomId == request.RoomId)
            {
                response.Conflicts.Add(new ConflictInfo
                {
                    Type = "Room",
                    ConflictingLessonId = lesson.Id,
                    Description = "Аудитория уже занята в это время"
                });
            }
        }

        response.HasConflicts = response.Conflicts.Count > 0;
        return response;
    }
}
