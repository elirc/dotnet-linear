using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace NetLinear.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IConfiguration configuration) : ControllerBase
{
    [HttpPost("dev-login")]
    public ActionResult<AuthResponse> DevLogin()
    {
        var userId = Guid.Parse("88cbf42e-8ac9-4733-908b-bf7df5240fbd");
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, "demo@netlinear.local"),
            new Claim(ClaimTypes.Name, "Demo User")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SigningKey"]!)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            configuration["Jwt:Issuer"],
            configuration["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return Ok(new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), "dev-refresh-token"));
    }
}

public sealed record AuthResponse(string AccessToken, string RefreshToken);
