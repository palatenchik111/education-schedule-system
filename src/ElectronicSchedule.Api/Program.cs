using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Подключение к PostgreSQL через конфигурацию
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException(
        "Строка подключения 'DefaultConnection' не задана в конфигурации. " +
        "Проверьте appsettings.json или переменную окружения ConnectionStrings__DefaultConnection.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
        npgsqlOptions.CommandTimeout(30);
    }));

builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<IConflictCheckService, ConflictCheckService>();
builder.Services.AddScoped<LessonCreationService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Электронное расписание API",
        Version = "v1",
        Description = "API для управления расписанием образовательной организации"
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Применение миграций при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // Применяем все ожидающие миграции
        db.Database.Migrate();
        app.Logger.LogInformation("Миграции базы данных успешно применены");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Ошибка при применении миграций базы данных");
        throw;
    }

    var seedEnabled = builder.Configuration.GetValue<bool>("SeedData:Enabled");
    if (seedEnabled)
    {
        try
        {
            await DbSeeder.SeedAsync(db);
            app.Logger.LogInformation("Демонстрационные данные загружены");
        }
        catch (Exception ex)
        {
            app.Logger.LogWarning(ex, "Не удалось загрузить демонстрационные данные");
        }
    }
    else
    {
        app.Logger.LogInformation("Загрузка демонстрационных данных отключена в конфигурации");
    }
}

// Middleware
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Electronic Schedule API v1");
    c.RoutePrefix = "swagger";
});

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
