using System.ComponentModel.DataAnnotations;

namespace TrainingCenter.Api.DTOs.Auth;

public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class RegisterDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
}

public record AuthResponseDto(string Token, DateTime Expiration, string Email);
