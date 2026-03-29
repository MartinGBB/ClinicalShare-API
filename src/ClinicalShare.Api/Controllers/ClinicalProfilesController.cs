namespace ClinicalShare.Api.Controllers;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Application.UseCases.ClinicalProfile;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ClinicalProfilesController(RegisterClinicalProfileUseCase registerClinicalProfileUseCase) : ControllerBase
{
  private readonly RegisterClinicalProfileUseCase _registerClinicalProfileUseCase = registerClinicalProfileUseCase;

  [HttpPost]
  public async Task<IActionResult> Register([FromBody] RegisterClinicalProfileRequest request)
  {
    try
    {
      var clinicalProfileId = await _registerClinicalProfileUseCase.ExecuteAsync(request);
      return CreatedAtAction(nameof(Register), new { id = clinicalProfileId }, new { id = clinicalProfileId });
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