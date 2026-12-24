using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using TrainingCenter.Api.Services;
using TrainingCenter.Api.Models;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TrainingCenter.Api.Data;

var builder = WebApplication.CreateBuilder(args);
var connection = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("Default"));
connection.Password = Environment.GetEnvironmentVariable("TRAINING_DB_PASSWORD") ?? connection.Password;
builder.Services.AddDbContext<TrainingCenterDbContext>(options =>
    options.UseNpgsql(connection.ConnectionString));
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(builder.Configuration["AngularOrigin"]!).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
var secret = builder.Configuration["Jwt:Key"];
var key = new SymmetricSecurityKey(string.IsNullOrEmpty(secret)
    ? RandomNumberGenerator.GetBytes(32) : Convert.FromBase64String(secret));
builder.Services.AddSingleton(new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
builder.Services.AddAuthentication("Bearer").AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true, IssuerSigningKey = key,
        ValidateIssuer = true, ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true, ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true, ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
