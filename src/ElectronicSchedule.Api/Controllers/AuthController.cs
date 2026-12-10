using Microsoft.AspNetCore.Mvc;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // Хардкод пользователей (для учебного проекта)
    private static readonly Dictionary<string, (string Password, string Role)> Users = new()
    {
        ["admin"] = ("admin123", "admin"),
        ["user"] = ("user123", "user")
    };

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Логин и пароль обязательны" });
        }

        if (Users.TryGetValue(request.Login, out var user) && user.Password == request.Password)
        {
            return Ok(new
            {
                success = true,
                login = request.Login,
                role = user.Role,
                message = "Вход выполнен успешно"
            });
        }

        return Unauthorized(new { success = false, message = "Неверный логин или пароль" });
    }
}

public record LoginRequest(string Login, string Password);
