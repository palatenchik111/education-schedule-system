using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ElectronicSchedule.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private const string SecretKey = "SuperSecretKeyForEducationProject2026";

    private static readonly Dictionary<string, (string Password, string Role)> Users = new()
    {
        { "admin", ("admin123", "admin") },
        { "user", ("user123", "user") }
    };

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Login) || string.IsNullOrEmpty(request.Password))
        {
            return Ok(new { success = false, message = "Введите логин и пароль" });
        }

        if (!Users.TryGetValue(request.Login, out var user) || user.Password != request.Password)
        {
            return Ok(new { success = false, message = "Неправильный пароль или имя пользователя" });
        }

        var token = GenerateJwtToken(request.Login, user.Role);

        return Ok(new
        {
            success = true,
            login = request.Login,
            role = user.Role,
            token = token,
            message = "Вход выполнен успешно"
        });
    }

    private static string GenerateJwtToken(string login, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, login),
            new Claim(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: null,
            audience: null,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
