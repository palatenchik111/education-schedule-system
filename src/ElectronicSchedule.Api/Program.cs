using ElectronicSchedule.Api.Data;
using ElectronicSchedule.Api.Services;
using ElectronicSchedule.Conflicts;
using ElectronicSchedule.Contracts;
using ElectronicSchedule.Reference;
using ElectronicSchedule.Schedule;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// === JWT Аутентификация ===
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? "EducationScheduleDefaultSecretKeyForDevelopmentOnly2026!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ElectronicSchedule";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "ElectronicScheduleUsers";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// === База данных ===
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException(
        "Строка подключения 'DefaultConnection' не задана в конфигурации. " +
        "Проверьте appsettings.json или переменную окружения ConnectionStrings__DefaultConnection.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
        npgsqlOptions.CommandTimeout(30);
    });

    // Игнорируем предупреждение о pending model changes
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});

builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

// === Сервисы ===
builder.Services.AddScoped<IConflictCheckService, ConflictCheckService>();
builder.Services.AddScoped<IReferenceDataService, ReferenceService>();
builder.Services.AddScoped<LessonService>();
builder.Services.AddSingleton<AuthService>();

// === Контроллеры и Swagger ===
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

    // Добавляем поддержку JWT в Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// === Миграции и seed ===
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
        app.Logger.LogError(ex, "Ошибка при применении миграций базы данных. " +
            "Проверьте подключение к PostgreSQL и наличие миграций.");
        throw;
    }

    // Заполнение демонстрационными данными (если включено в конфигурации)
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

// === Middleware ===
app.UseAuthentication();
app.UseAuthorization();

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
