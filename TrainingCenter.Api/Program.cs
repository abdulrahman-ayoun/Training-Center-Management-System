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
// Only initialize a fresh local demo. SQL runs once per database, even if users delete all students.
if (app.Environment.IsDevelopment() && connection.Database == "TrainingCenterDemo")
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TrainingCenterDbContext>();
    await using var transaction = await db.Database.BeginTransactionAsync();
    await db.Database.ExecuteSqlRawAsync("""
        SELECT pg_advisory_xact_lock(7362194);
        INSERT INTO "Students" ("Name","Email","Age","Major","Phone")
        SELECT * FROM (VALUES
            ('Ahmad Khalil','ahmad.khalil@example.org',23,'Software Engineering','0791234567'),
            ('Sara Nasser','sara.nasser@example.org',22,'Computer Science','0781234567')
        ) AS sample(name,email,age,major,phone)
        WHERE NOT EXISTS (SELECT 1 FROM "Students")
          AND NOT (SELECT is_called FROM "Students_Id_seq");
        """);
    await transaction.CommitAsync();
}
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
