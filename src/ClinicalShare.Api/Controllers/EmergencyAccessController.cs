namespace ClinicalShare.Api.Controllers;

using ClinicalShare.Application.DTOs.EmergencyAccess;
using ClinicalShare.Application.UseCases.EmergencyAccess;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmergencyAccessController(CreateEmergencyAccessUseCase createEmergencyAccessUseCase) : ControllerBase
{
  private readonly CreateEmergencyAccessUseCase _createEmergencyAccessUseCase = createEmergencyAccessUseCase;

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateEmergencyAccessRequest request)
  {
    try
    {
      var accessGuid = await _createEmergencyAccessUseCase.ExecuteAsync(request);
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
}