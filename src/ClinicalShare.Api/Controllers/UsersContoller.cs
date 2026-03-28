namespace ClinicalShare.Api.Controllers;

using ClinicalShare.Application.DTOs.User;
using ClinicalShare.Application.UseCases.User;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController(RegisterUserUseCase registerUserUseCase) : ControllerBase
{
  private readonly RegisterUserUseCase _registerUserUseCase = registerUserUseCase;

  [HttpPost]
  public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
  {
    try
    {
      var userId = await _registerUserUseCase.ExecuteAsync(request);
      return CreatedAtAction(nameof(Register), new { id = userId }, new { Id = userId });
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { Error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
      return Conflict(new { Error = ex.Message });
    }
  }
}