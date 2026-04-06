namespace ClinicalShare.Api.Controllers;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Application.UseCases.ClinicalProfile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClinicalProfilesController(
  RegisterClinicalProfileUseCase registerClinicalProfileUseCase,
  UpdateClinicalProfileUseCase updateClinicalProfileUseCase,
  GetClinicalProfileDetailUseCase getClinicalProfileDetailUseCase
  ) : ControllerBase
{

  [HttpGet("{clinicalProfileId}")]
  public async Task<IActionResult> GetClinicalProfileDetail(Guid clinicalProfileId)
  {
    try
    {
      var basicInfo = await getClinicalProfileDetailUseCase.ExecuteAsync(clinicalProfileId);
      return Ok(basicInfo);
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
  }

  [HttpPost]
  public async Task<IActionResult> Register([FromBody] RegisterClinicalProfileRequest request)
  {
    try
    {
      var clinicalProfileId = await registerClinicalProfileUseCase.ExecuteAsync(request);
      return CreatedAtAction(nameof(Register), new { clinicalProfileId }, new { clinicalProfileId });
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

  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateClinicalProfile(Guid id, [FromBody] UpdateClinicalProfileRequest request)
  {
    try
    {
      await updateClinicalProfileUseCase.ExecuteAsync(id, request);
      return NoContent();
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
  }
}