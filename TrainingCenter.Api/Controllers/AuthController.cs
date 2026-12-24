using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Api.DTOs.Auth;
using TrainingCenter.Api.Services;

namespace TrainingCenter.Api.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!await service.Register(dto)) return Conflict(new { message = "Email already registered." });
        return StatusCode(201, new { message = "Account created." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await service.Login(dto);
        if (result == null) return Unauthorized(new { message = "Incorrect email or password." });
        return Ok(result);
    }
}
