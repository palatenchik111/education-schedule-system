using ElectronicSchedule.Contracts;
using ElectronicSchedule.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicSchedule.Api.Services;

public class ReferenceService : IReferenceDataService
{
    private readonly ApplicationDbContext _db;

    public ReferenceService(ApplicationDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<OperationResult> ValidateLessonReferencesAsync(
        Guid groupId,
        Guid teacherId,
        Guid disciplineId,
        Guid roomId,
        CancellationToken cancellationToken = default)
    {
        if (groupId == Guid.Empty)
            return OperationResult.Fail("INVALID_GROUP", "Не указан идентификатор группы");

        if (teacherId == Guid.Empty)
            return OperationResult.Fail("INVALID_TEACHER", "Не указан идентификатор преподавателя");

        if (disciplineId == Guid.Empty)
            return OperationResult.Fail("INVALID_DISCIPLINE", "Не указан идентификатор дисциплины");

        if (roomId == Guid.Empty)
            return OperationResult.Fail("INVALID_ROOM", "Не указан идентификатор аудитории");

        if (!await _db.Groups.AnyAsync(g => g.Id == groupId, cancellationToken))
            return OperationResult.Fail("GROUP_NOT_FOUND", "Группа не найдена");

        if (!await _db.Teachers.AnyAsync(t => t.Id == teacherId, cancellationToken))
            return OperationResult.Fail("TEACHER_NOT_FOUND", "Преподаватель не найден");

        if (!await _db.Disciplines.AnyAsync(d => d.Id == disciplineId, cancellationToken))
            return OperationResult.Fail("DISCIPLINE_NOT_FOUND", "Дисциплина не найдена");

        if (!await _db.Rooms.AnyAsync(r => r.Id == roomId, cancellationToken))
            return OperationResult.Fail("ROOM_NOT_FOUND", "Аудитория не найдена");

        return OperationResult.Ok();
    }

    public async Task<OperationResult> CreateGroupAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("INVALID_NAME", "Название группы обязательно");

        if (name.Length > 100)
            return OperationResult.Fail("NAME_TOO_LONG", "Название группы не должно превышать 100 символов");

        if (await _db.Groups.AnyAsync(g => g.Name == name.Trim(), cancellationToken))
            return OperationResult.Fail("DUPLICATE_NAME", "Группа с таким названием уже существует");

        var group = new GroupEntity { Id = Guid.NewGuid(), Name = name.Trim() };
        _db.Groups.Add(group);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Группа создана", group);
    }

    public async Task<OperationResult> UpdateGroupAsync(Guid id, string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("INVALID_NAME", "Название группы обязательно");

        if (name.Length > 100)
            return OperationResult.Fail("NAME_TOO_LONG", "Название группы не должно превышать 100 символов");

        var group = await _db.Groups.FindAsync(new object[] { id }, cancellationToken);
        if (group == null)
            return OperationResult.Fail("GROUP_NOT_FOUND", "Группа не найдена");

        if (await _db.Groups.AnyAsync(g => g.Name == name.Trim() && g.Id != id, cancellationToken))
            return OperationResult.Fail("DUPLICATE_NAME", "Группа с таким названием уже существует");

        group.Name = name.Trim();
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Группа обновлена");
    }

    public async Task<OperationResult> DeleteGroupAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var group = await _db.Groups.FindAsync(new object[] { id }, cancellationToken);
        if (group == null)
            return OperationResult.Fail("GROUP_NOT_FOUND", "Группа не найдена");

        if (await _db.Lessons.AnyAsync(l => l.GroupId == id, cancellationToken))
            return OperationResult.Fail("HAS_REFERENCES", "Нельзя удалить группу, на которую есть ссылки в занятиях");

        _db.Groups.Remove(group);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Группа удалена");
    }

    public async Task<OperationResult> CreateTeacherAsync(string fullName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return OperationResult.Fail("INVALID_NAME", "ФИО преподавателя обязательно");

        if (fullName.Length > 200)
            return OperationResult.Fail("NAME_TOO_LONG", "ФИО преподавателя не должно превышать 200 символов");

        if (await _db.Teachers.AnyAsync(t => t.FullName == fullName.Trim(), cancellationToken))
            return OperationResult.Fail("DUPLICATE_NAME", "Преподаватель с таким ФИО уже существует");

        var teacher = new TeacherEntity { Id = Guid.NewGuid(), FullName = fullName.Trim() };
        _db.Teachers.Add(teacher);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Преподаватель создан", teacher);
    }

    public async Task<OperationResult> UpdateTeacherAsync(Guid id, string fullName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return OperationResult.Fail("INVALID_NAME", "ФИО преподавателя обязательно");

        if (fullName.Length > 200)
            return OperationResult.Fail("NAME_TOO_LONG", "ФИО преподавателя не должно превышать 200 символов");

        var teacher = await _db.Teachers.FindAsync(new object[] { id }, cancellationToken);
        if (teacher == null)
            return OperationResult.Fail("TEACHER_NOT_FOUND", "Преподаватель не найден");

        if (await _db.Teachers.AnyAsync(t => t.FullName == fullName.Trim() && t.Id != id, cancellationToken))
            return OperationResult.Fail("DUPLICATE_NAME", "Преподаватель с таким ФИО уже существует");

        teacher.FullName = fullName.Trim();
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Преподаватель обновлён");
    }

    public async Task<OperationResult> DeleteTeacherAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var teacher = await _db.Teachers.FindAsync(new object[] { id }, cancellationToken);
        if (teacher == null)
            return OperationResult.Fail("TEACHER_NOT_FOUND", "Преподаватель не найден");

        if (await _db.Lessons.AnyAsync(l => l.TeacherId == id, cancellationToken))
            return OperationResult.Fail("HAS_REFERENCES", "Нельзя удалить преподавателя, на которого есть ссылки в занятиях");

        _db.Teachers.Remove(teacher);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Преподаватель удалён");
    }

    public async Task<OperationResult> CreateDisciplineAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("INVALID_NAME", "Название дисциплины обязательно");

        if (name.Length > 100)
            return OperationResult.Fail("NAME_TOO_LONG", "Название дисциплины не должно превышать 100 символов");

        if (await _db.Disciplines.AnyAsync(d => d.Name == name.Trim(), cancellationToken))
            return OperationResult.Fail("DUPLICATE_NAME", "Дисциплина с таким названием уже существует");

        var discipline = new DisciplineEntity { Id = Guid.NewGuid(), Name = name.Trim() };
        _db.Disciplines.Add(discipline);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Дисциплина создана", discipline);
    }

    public async Task<OperationResult> UpdateDisciplineAsync(Guid id, string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("INVALID_NAME", "Название дисциплины обязательно");

        if (name.Length > 100)
            return OperationResult.Fail("NAME_TOO_LONG", "Название дисциплины не должно превышать 100 символов");

        var discipline = await _db.Disciplines.FindAsync(new object[] { id }, cancellationToken);
        if (discipline == null)
            return OperationResult.Fail("DISCIPLINE_NOT_FOUND", "Дисциплина не найдена");

        if (await _db.Disciplines.AnyAsync(d => d.Name == name.Trim() && d.Id != id, cancellationToken))
            return OperationResult.Fail("DUPLICATE_NAME", "Дисциплина с таким названием уже существует");

        discipline.Name = name.Trim();
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Дисциплина обновлена");
    }

    public async Task<OperationResult> DeleteDisciplineAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var discipline = await _db.Disciplines.FindAsync(new object[] { id }, cancellationToken);
        if (discipline == null)
            return OperationResult.Fail("DISCIPLINE_NOT_FOUND", "Дисциплина не найдена");

        if (await _db.Lessons.AnyAsync(l => l.DisciplineId == id, cancellationToken))
            return OperationResult.Fail("HAS_REFERENCES", "Нельзя удалить дисциплину, на которую есть ссылки в занятиях");

        _db.Disciplines.Remove(discipline);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Дисциплина удалена");
    }

    public async Task<OperationResult> CreateRoomAsync(string number, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(number))
            return OperationResult.Fail("INVALID_NUMBER", "Номер аудитории обязателен");

        if (number.Length > 20)
            return OperationResult.Fail("NUMBER_TOO_LONG", "Номер аудитории не должен превышать 20 символов");

        if (await _db.Rooms.AnyAsync(r => r.Number == number.Trim(), cancellationToken))
            return OperationResult.Fail("DUPLICATE_NUMBER", "Аудитория с таким номером уже существует");

        var room = new RoomEntity { Id = Guid.NewGuid(), Number = number.Trim() };
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Аудитория создана", room);
    }

    public async Task<OperationResult> UpdateRoomAsync(Guid id, string number, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(number))
            return OperationResult.Fail("INVALID_NUMBER", "Номер аудитории обязателен");

        if (number.Length > 20)
            return OperationResult.Fail("NUMBER_TOO_LONG", "Номер аудитории не должен превышать 20 символов");

        var room = await _db.Rooms.FindAsync(new object[] { id }, cancellationToken);
        if (room == null)
            return OperationResult.Fail("ROOM_NOT_FOUND", "Аудитория не найдена");

        if (await _db.Rooms.AnyAsync(r => r.Number == number.Trim() && r.Id != id, cancellationToken))
            return OperationResult.Fail("DUPLICATE_NUMBER", "Аудитория с таким номером уже существует");

        room.Number = number.Trim();
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Аудитория обновлена");
    }

    public async Task<OperationResult> DeleteRoomAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var room = await _db.Rooms.FindAsync(new object[] { id }, cancellationToken);
        if (room == null)
            return OperationResult.Fail("ROOM_NOT_FOUND", "Аудитория не найдена");

        if (await _db.Lessons.AnyAsync(l => l.RoomId == id, cancellationToken))
            return OperationResult.Fail("HAS_REFERENCES", "Нельзя удалить аудиторию, на которую есть ссылки в занятиях");

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync(cancellationToken);

        return OperationResult.Ok("Аудитория удалена");
    }

    public async Task<IEnumerable<GroupDto>> GetGroupsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Groups
            .OrderBy(g => g.Name)
            .Select(g => new GroupDto { Id = g.Id, Name = g.Name })
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TeacherDto>> GetTeachersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Teachers
            .OrderBy(t => t.FullName)
            .Select(t => new TeacherDto { Id = t.Id, FullName = t.FullName })
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<DisciplineDto>> GetDisciplinesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Disciplines
            .OrderBy(d => d.Name)
            .Select(d => new DisciplineDto { Id = d.Id, Name = d.Name })
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<RoomDto>> GetRoomsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Rooms
            .OrderBy(r => r.Number)
            .Select(r => new RoomDto { Id = r.Id, Number = r.Number })
            .ToListAsync(cancellationToken);
    }
}
