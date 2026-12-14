# Stage 1 — Electronic Schedule System

## 1. Цель проекта

Разработать информационную систему электронного расписания учебных занятий с REST API, базой данных PostgreSQL, разграничением прав доступа и проверкой конфликтов при размещении занятий.

## 2. Функциональность системы

Система обеспечивает:
- ведение справочников групп, преподавателей, дисциплин и аудиторий;
- создание занятия при отсутствии конфликтов по группе, преподавателю и аудитории;
- изменение и перенос занятия без отдельного статуса `Moved`;
- публикацию и отмену занятия;
- хранение истории изменений занятия;
- выборку расписания с фильтрацией по группе, преподавателю, дисциплине, аудитории, дате и признаку публикации;
- JWT-аутентификацию и ролевую авторизацию;
- Swagger-документацию и статический веб-интерфейс.

## 3. Архитектура

Приложение представляет собой модульный монолит на .NET 9.

### 3.1. Функциональные модули и проекты

| Проект | Расположение | Ответственность |
|---|---|---|
| `ElectronicSchedule.Contracts` | `src/ElectronicSchedule.Contracts/` | Доменные сущности, DTO, `OperationResult`, `LessonConstants`, интерфейс `IReferenceDataService` |
| `ElectronicSchedule.Conflicts` | `src/ElectronicSchedule.Conflicts/` | Контракты проверки конфликтов: `IConflictCheckService`, `CheckConflictsRequest`, `CheckConflictsResponse`, `ConflictInfo` |
| `ElectronicSchedule.Schedule` | `src/ElectronicSchedule.Schedule/` | `LessonService` — создание, изменение, публикация, отмена занятия, транзакции, запись истории |
| `ElectronicSchedule.Reference` | `src/ElectronicSchedule.Reference/` | Модуль справочных данных |
| `ElectronicSchedule.Api` | `src/ElectronicSchedule.Api/` | Точка входа ASP.NET Core, контроллеры, `ApplicationDbContext`, `DbSeeder`, JWT, Swagger, DI, `ReferenceService`, `ConflictCheckService` |

Итого: 4 функциональных модуля (`Contracts`, `Conflicts`, `Schedule`, `Reference`) и хост-приложение `Api`.

### 3.2. Внутренние зависимости

- `ElectronicSchedule.Api` зависит от `Contracts`, `Conflicts`, `Schedule`, `Reference`;
- `ElectronicSchedule.Schedule` использует `Contracts` и `Conflicts`;
- `ElectronicSchedule.Conflicts` использует `Contracts`;
- `ElectronicSchedule.Reference` относится к справочному контуру;
- `ElectronicSchedule.Contracts` не зависит от остальных проектов.

### 3.3. Внешние зависимости

- ASP.NET Core 9;
- Entity Framework Core 9;
- Npgsql.EntityFrameworkCore.PostgreSQL;
- Microsoft.AspNetCore.Authentication.JwtBearer;
- Swashbuckle.AspNetCore;
- xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing, Microsoft.EntityFrameworkCore.InMemory (для тестов).

## 4. Программные контракты и DTO

Основные типы:
- `CreateLessonRequest` — `GroupId`, `TeacherId`, `DisciplineId`, `RoomId`, `Date`, `StartTime`, `EndTime`, `LessonType`;
- `CheckConflictsRequest` — `Id`, `GroupId`, `TeacherId`, `DisciplineId`, `RoomId`, `Date`, `StartTime`, `EndTime`;
- `CheckConflictsResponse` — `HasConflicts`, `Conflicts`;
- `ConflictInfo` — `Type`, `ConflictingLessonId`, `Description`;
- `LessonViewDto` — `Id`, `GroupName`, `TeacherName`, `DisciplineName`, `RoomNumber`, `Date`, `StartTime`, `EndTime`, `LessonType`, `Status`;
- `LessonEntity` — сущность занятия;
- `LessonHistoryEntity` — запись истории изменения занятия;
- `OperationResult` — результат операции (`Success`, `ErrorCode`, `Message`, `Data`).

## 5. Состояния занятия

Используются статусы:
- `Draft` — черновик;
- `Published` — опубликовано;
- `Cancelled` — отменено.

Статус `Moved` не используется. Перенос занятия выполняется через `PUT /api/schedule/lessons/{id}` с фиксацией события `Updated` в истории занятия.

Правила переходов:
- создание занятия → `Draft`;
- публикация `Draft` → `Published`;
- отмена `Draft` или `Published` → `Cancelled`;
- редактирование `Published` запрещено (`CANNOT_EDIT_PUBLISHED`);
- публикация `Cancelled` запрещена (`CANNOT_PUBLISH_CANCELLED`);
- повторная отмена запрещена (`ALREADY_CANCELLED`);
- при изменении `Cancelled` занятие переводится в `Draft`.

## 6. История изменений

Реализована история изменений отдельного занятия: сущность `LessonHistoryEntity`, записи создаются сервисом `LessonService` при действиях `Created`, `Updated`, `Published`, `Cancelled`.

Отдельная история версий расписания целиком не реализована; фактическая функциональность ограничена историей занятия и доступна по `GET /api/schedule/lessons/{id}/history`.

## 7. Маршруты API

Актуальные маршруты:
- `POST /api/auth/login`;
- `GET /api/schedule`;
- `GET /api/schedule/lessons/{id}`;
- `GET /api/schedule/lessons/{id}/history`;
- `POST /api/schedule/lessons`;
- `PUT /api/schedule/lessons/{id}`;
- `POST /api/schedule/lessons/{id}/publish`;
- `DELETE /api/schedule/lessons/{id}`;
- `POST /api/schedule/check-conflicts`;
- справочники: `/api/groups`, `/api/teachers`, `/api/disciplines`, `/api/rooms`.

Маршрут `POST /api/schedule/publish` отсутствует; публикация выполняется через `POST /api/schedule/lessons/{id}/publish`.

## 8. Проверка конфликтов

Конфликт проверяется при создании, изменении и публикации занятия по:
- группе;
- преподавателю;
- аудитории.

Отменённые занятия (`Cancelled`) в проверке конфликтов не участвуют.

## 9. Аутентификация и авторизация

- Вход: `POST /api/auth/login`.
- JWT Bearer, срок действия — 8 часов.
- Роли: `admin`, `user`.
- Операции изменения расписания и справочников требуют роль `admin`.
- Чтение расписания и проверка конфликтов доступны анонимно.

## 10. Тестирование

Запуск тестов:

```bash
dotnet test
```

## 11. Изменения относительно первоначального проектного этапа

Зафиксированные изменения и их обоснование:
- SQLite заменён на PostgreSQL для обеспечения транзакционности и ограничений целостности;
- модуль `ReferenceModule` приведён к фактическому проекту `ElectronicSchedule.Reference` и сервису `ReferenceService`;
- добавлен и зафиксирован интерфейс `IReferenceDataService`;
- распределение ответственности модулей синхронизировано с фактической структурой решения;
- DTO приведены к фактически реализованным контрактам;
- статус `Moved` исключён как избыточный: перенос выполняется через обновление занятия и фиксируется в истории как `Updated`;
- маршрут публикации приведён к `POST /api/schedule/lessons/{id}/publish`;
- маршрут проверки конфликтов приведён к `POST /api/schedule/check-conflicts`;
- пути артефактов приведены к `src/ElectronicSchedule.Contracts/` и другим фактическим каталогам;
- формулировка «При создании заказа» исправлена на «При создании занятия»;
- перечень функциональных модулей синхронизирован с таблицей ответственности (4 модуля: `Contracts`, `Conflicts`, `Schedule`, `Reference`);
- история изменений зафиксирована на уровне истории занятия (`LessonHistoryEntity`).