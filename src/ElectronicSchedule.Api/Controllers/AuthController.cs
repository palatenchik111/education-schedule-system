using ElectronicSchedule.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Вход в систему. Возвращает JWT-токен.
    /// Для учебного проекта: логин = username, пароль = "password123" (любой).
    /// Роли: admin (сотрудник учебного отдела), user (пользователь).
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return Unauthorized(new { message = "Логин и пароль обязательны" });
        }

        // Упрощённая проверка для учебного проекта
        string role;
        if (request.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            role = "admin";
        else
            role = "user";

        var token = _authService.GenerateToken(request.Username, role);

        return Ok(new
        {
            token,
            username = request.Username,
            role,
            expiresIn = 43200 // 12 часов в секундах
        });
    }

    /// <summary>
    /// Получить информацию о текущем пользователе.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public IActionResult GetMe()
    {
        var username = User.Identity?.Name ?? "unknown";
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "user";

        return Ok(new { username, role });
    }
}

public record LoginRequest(string Username, string Password);
