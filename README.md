# Electronic Schedule System

Информационная система электронного расписания учебных занятий (ASP.NET Core 9, PostgreSQL, EF Core, JWT).

## Назначение проекта

Приложение предназначено для ведения расписания учебных занятий:
- ведение справочников групп, преподавателей, дисциплин и аудиторий;
- создание, изменение, публикация и отмена занятий;
- проверка конфликтов по группе, преподавателю и аудитории;
- хранение истории изменений занятия;
- фильтрация расписания;
- REST API, Swagger и веб-интерфейс.

## Требования

- .NET SDK 9.0 или новее;
- Git;
- Docker и Docker Compose (для запуска PostgreSQL);
- PostgreSQL 16 (поднимается через `docker-compose.yml`).

Проверка версии .NET:

```bash
dotnet --version
```

## Структура проекта

```text
education-schedule-system/
├── src/
│   ├── ElectronicSchedule.Contracts/
│   ├── ElectronicSchedule.Conflicts/
│   ├── ElectronicSchedule.Schedule/
│   ├── ElectronicSchedule.Reference/
│   └── ElectronicSchedule.Api/
├── tests/
│   ├── ElectronicSchedule.UnitTests/
│   └── ElectronicSchedule.IntegrationTests/
├── docs/
├── docker-compose.yml
├── ElectronicSchedule.sln
└── README.md
```

## Клонирование репозитория

```bash
git clone https://github.com/palatenchik111/education-schedule-system.git
cd education-schedule-system
```

## Восстановление зависимостей

```bash
dotnet restore
```

## Настройка подключения к базе данных

Строка подключения находится в `src/ElectronicSchedule.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5344;Database=ScheduleDb;Username=postgres;Password=postgres123"
  }
}
```

Запуск PostgreSQL:

```bash
docker-compose up -d
```

Проверка контейнера:

```bash
docker-compose ps
```

## Сборка

```bash
dotnet build
```

## Первоначальное создание базы данных

При запуске API миграции EF Core применяются автоматически:

```csharp
db.Database.Migrate();
```

При необходимости миграции можно применить вручную:

```bash
dotnet ef database update --project src/ElectronicSchedule.Api
```

## Запуск приложения

```bash
dotnet run --project src/ElectronicSchedule.Api
```

Адреса после запуска:
- Веб-интерфейс: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

## Демонстрационные данные

Управляются параметром `SeedData:Enabled` в `src/ElectronicSchedule.Api/appsettings.json`:

```json
{
  "SeedData": {
    "Enabled": true
  }
}
```

Загрузка и сброс демонстрационных данных:

```bash
docker-compose down -v
docker-compose up -d
dotnet run --project src/ElectronicSchedule.Api
```

## Тестовые учётные записи

- Администратор: `admin` / `admin123` (роль `admin`)
- Пользователь: `user` / `user123` (роль `user`)

## Выполнение тестов

```bash
dotnet test
```

Перед запуском интеграционных тестов база данных должна быть запущена (`docker-compose up -d`).

## Возможные ошибки при запуске и способы устранения

| Ошибка | Причина | Решение |
|---|---|---|
| `Connection refused` / `Failed to connect to localhost:5344` | PostgreSQL не запущен | Выполнить `docker-compose up -d` |
| `password authentication failed for user "postgres"` | Неверный пароль или строка подключения | Проверить `DefaultConnection` и `docker-compose.yml` |
| `address already in use :5344` | Порт 5344 занят | Остановить конфликтующий процесс или изменить порт в `docker-compose.yml` и `appsettings.json` |
| `address already in use :5000` | Порт 5000 занят | Остановить процесс или указать другой URL запуска |
| Несовместимая версия .NET SDK | Установлен SDK ниже 9.0 | Установить .NET SDK 9.0 |
| 401 при изменении расписания | Нет JWT или роль не `admin` | Получить токен через `POST /api/auth/login` и передать `Authorization: Bearer <token>` |