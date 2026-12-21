

using Microsoft.AspNetCore.Mvc;
using LedgerFlow.API.Services;
using LedgerFlow.API.DTOs.Auth;

namespace LedgerFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
  private readonly AuthService _authService;

  public AuthController(AuthService authService)
  {
    _authService = authService;
  }

  [HttpPost("register")]
  [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Register(
    [FromBody] RegisterRequest request)
  {
    try
    {
      var response = await _authService.RegisterAsync(request);

      return StatusCode(
        StatusCodes.Status201Created,
        response
      );
    }
    catch (InvalidOperationException exception)
    {
      return BadRequest(new
      {
        message = exception.Message
      });
    }
  }
}
