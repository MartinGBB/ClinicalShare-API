namespace ClinicalShare.Api.Controllers;

using ClinicalShare.Application.DTOs.Auth;
using ClinicalShare.Application.UseCases.Auth;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController(LoginUseCase loginUseCase) : ControllerBase
{
  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginRequest request)
  {
    try
    {
      var response = await loginUseCase.ExecuteAsync(request);
      return Ok(response);
    }
    catch (UnauthorizedAccessException ex)
    {
      return Unauthorized(new { Error = ex.Message });
    }
  }
}