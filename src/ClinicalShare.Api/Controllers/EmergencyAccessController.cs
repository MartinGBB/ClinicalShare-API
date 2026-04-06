namespace ClinicalShare.Api.Controllers;

using ClinicalShare.Application.DTOs.EmergencyAccess;
using ClinicalShare.Application.UseCases.EmergencyAccess;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmergencyAccessController(
  CreateEmergencyAccessUseCase createEmergencyAccessUseCase,
  RotateEmergencyAccessUseCase rotateEmergencyAccessUseCase,
  GetEmergencyProfileUseCase getEmergencyProfileUseCase,
  GetBasicEmergencyInfoUseCase getBasicEmergencyInfoUseCase) : ControllerBase
{
  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateEmergencyAccessRequest request)
  {
    try
    {
      var accessGuid = await createEmergencyAccessUseCase.ExecuteAsync(request);
      return CreatedAtAction(nameof(Create), new { accessId = accessGuid }, new { accessId = accessGuid });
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

  [HttpPut("rotate")]
  public async Task<IActionResult> Update(RotateEmergencyAccessRequest request)
  {
    try
    {
      var accessGuid = await rotateEmergencyAccessUseCase.ExecuteAsync(request);
      return Ok(new { accessId = accessGuid });
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { Error = ex.Message });
    }
  }

  [HttpGet("{accessGuid}/basic-info")]
  public async Task<IActionResult> GetBasicInfo(Guid accessGuid)
  {
    try
    {
      var basicInfo = await getBasicEmergencyInfoUseCase.ExecuteAsync(accessGuid);
      return Ok(basicInfo);
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
  }

  [HttpPost("validate")]
  public async Task<IActionResult> ValidateAccess([FromBody] ValidateEmergencyAccessRequest request)
  {
    try
    {
      var profileResponse = await getEmergencyProfileUseCase.ExecuteAsync(request);
      return Ok(profileResponse);
    }
    catch (UnauthorizedAccessException ex)
    {
      return Unauthorized(new { Error = ex.Message });
    }
    catch (KeyNotFoundException ex)
    {
      return NotFound(new { Error = ex.Message });
    }
  }
}