using System.Text;
using LedgerFlow.API.Configuration;
using LedgerFlow.API.Data;
using LedgerFlow.API.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();

// create password verify instance for each HTTP request
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<AuthService>();

// connecting to the sql server
builder.Services.AddDbContext<LedgerFlowDbContext>(options =>
  options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")
  ));

// checking jwt configurations
builder.Services
    .AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .Validate(settings =>
        !string.IsNullOrWhiteSpace(settings.Secret) &&
        Encoding.UTF8.GetByteCount(settings.Secret) >= 32,
        "JWT secret must be at least 32 bytes.")
    .Validate(settings =>
        !string.IsNullOrWhiteSpace(settings.Issuer) &&
        !string.IsNullOrWhiteSpace(settings.Audience) &&
        settings.ExpirationInMinutes > 0,
        "JWT configuration is invalid.")
    .ValidateOnStart();

builder.Services.AddScoped<JwtService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
