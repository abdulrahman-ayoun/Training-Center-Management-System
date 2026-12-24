using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TrainingCenter.Api.DTOs.Auth;
using TrainingCenter.Api.Models;
using TrainingCenter.Api.Data;
using Npgsql;

namespace TrainingCenter.Api.Services;

public class AuthService(TrainingCenterDbContext db, IPasswordHasher<User> hasher,
    IConfiguration config, SigningCredentials credentials)
{
    public async Task<bool> Register(RegisterDto dto)
    {
        var user = new User { Email = dto.Email.Trim().ToLowerInvariant() };
        if (await db.Users.AnyAsync(u => u.Email == user.Email)) return false;
        user.PasswordHash = hasher.HashPassword(user, dto.Password);
        db.Users.Add(user);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
        { return false; }
        return true;
    }

    public async Task<AuthResponseDto?> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null || hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password)
            == PasswordVerificationResult.Failed) return null;
        var expiry = DateTime.UtcNow.AddMinutes(config.GetValue<int>("Jwt:Minutes"));
        var claims = new[] { new Claim("sub", user.Id.ToString()), new Claim("email", user.Email) };
        var jwt = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"],
            claims, expires: expiry, signingCredentials: credentials);
        return new AuthResponseDto(new JwtSecurityTokenHandler().WriteToken(jwt), expiry, user.Email);
    }
}
