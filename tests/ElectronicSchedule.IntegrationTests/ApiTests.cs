using System.Net;
using System.Text;
using System.Text.Json;
using ElectronicSchedule.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ElectronicSchedule.IntegrationTests;

public class ApiTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private static StringContent Json(object body) =>
        new(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

    [Fact]
    public async Task CreateLesson_WithoutAuth_Returns401()
    {
        var client = _factory.CreateClient();
        var body = new
        {
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today).ToString(),
            StartTime = "09:00:00",
            EndTime = "10:30:00",
            LessonType = "Лекция"
        };
        var response = await client.PostAsync("/api/schedule/lessons", Json(body));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateLesson_WithNonExistentReferences_Returns400()
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsync("/api/auth/login",
            Json(new { login = "admin", password = "admin123" }));
        var token = JsonDocument.Parse(await login.Content.ReadAsStringAsync())
            .RootElement.GetProperty("token").GetString()!;

        var body = new
        {
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today).ToString(),
            StartTime = "09:00:00",
            EndTime = "10:30:00",
            LessonType = "Лекция"
        };
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/schedule/lessons")
        {
            Content = Json(body)
        };
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CheckConflicts_Returns200()
    {
        var client = _factory.CreateClient();
        var request = new CheckConflictsRequest
        {
            GroupId = Guid.NewGuid(),
            TeacherId = Guid.NewGuid(),
            DisciplineId = Guid.NewGuid(),
            RoomId = Guid.NewGuid(),
            Date = DateOnly.FromDateTime(DateTime.Today),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30)
        };
        var response = await client.PostAsync("/api/schedule/check-conflicts", Json(request));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsync("/api/auth/login",
            Json(new { login = "admin", password = "admin123" }));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("token", await response.Content.ReadAsStringAsync());
    }
}
