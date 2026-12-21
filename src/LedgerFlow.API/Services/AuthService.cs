

using LedgerFlow.API.Data;
using LedgerFlow.API.DTOs.Auth;
using LedgerFlow.API.Entities;
using LedgerFlow.API.Services;
using Microsoft.EntityFrameworkCore;

public class AuthService
{
  private readonly LedgerFlowDbContext _dbContext;
  private readonly PasswordService _passwordService;

  public AuthService(
    LedgerFlowDbContext dbContext,
    PasswordService passwordService
  )
  {
    _dbContext = dbContext;
    _passwordService = passwordService;
  }

  public async Task<RegisterResponse> RegisterAsync(
    RegisterRequest request)
  {
    var normalizedEmail = request.Email.Trim().ToLowerInvariant();

    var existingUser = await _dbContext.Users.AnyAsync(user => user.Email == normalizedEmail);

    if (existingUser)
    {
      throw new InvalidOperationException(
        "An account with this email already exists");
    }

    var user = new User
    {
      FirstName = request.FirstName.Trim(),
      LastName = request.LastName.Trim(),
      Email = normalizedEmail,
      PasswordHash = _passwordService.HashPassword(request.Password)
    };

    _dbContext.Users.Add(user);

    await _dbContext.SaveChangesAsync();

    return new RegisterResponse
    {
      Id = user.Id,
      FirstName = user.FirstName,
      LastName = user.LastName,
      Email = user.Email,
      CreatedAt = user.CreatedAt
    };
  }

}