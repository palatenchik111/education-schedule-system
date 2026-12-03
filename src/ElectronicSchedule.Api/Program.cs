using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Schedule;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Настройка базы данных SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? "Data Source=schedule.db"));

// Регистрация модулей проекта через Dependency Injection
builder.Services.AddScoped<IConflictCheckService, ConflictCheckService>();
builder.Services.AddScoped<LessonCreationService>();

// Контроллеры и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Электронное расписание API",
        Version = "v1",
        Description = "API для хранения, просмотра и формирования электронного расписания образовательной организации"
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Создание базы и наполнение демонстрационными данными
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    await DbSeeder.SeedAsync(db);
}


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.DocumentTitle = "Электронное расписание API";
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Electronic Schedule API v1");
});


app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
