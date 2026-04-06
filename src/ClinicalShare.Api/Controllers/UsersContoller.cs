namespace ClinicalShare.Api.Controllers;

using ClinicalShare.Application.DTOs.User;
using ClinicalShare.Application.UseCases.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController(
  RegisterUserUseCase registerUserUseCase,
  GetUserByIdUseCase getUserByIdUseCase,
  UpdatePersonalDataUseCase updatePersonalDataUseCase,
  DeleteUserUseCase deleteUserUseCase) : ControllerBase
{
  private readonly RegisterUserUseCase _registerUserUseCase = registerUserUseCase;
  private readonly GetUserByIdUseCase _getUserByIdUseCase = getUserByIdUseCase;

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

  [Authorize]
  [HttpGet("{id}")]
  public async Task<IActionResult> GetById(Guid id)
  {
    try
    {
      var user = await _getUserByIdUseCase.ExecuteAsync(id);
      return Ok(user);
    }
    catch (ArgumentException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
  }

  [Authorize]
  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(Guid id)
  {
    try
    {
      await deleteUserUseCase.ExecuteAsync(id);
      return NoContent();
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
  }

  [Authorize]
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdatePersonalData(Guid id, [FromBody] UpdatePersonalDataRequest request)
  {
    try
    {
      await updatePersonalDataUseCase.ExecuteAsync(id, request);
      return NoContent();
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
  }
}
