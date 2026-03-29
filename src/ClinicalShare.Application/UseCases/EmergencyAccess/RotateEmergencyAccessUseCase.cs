namespace ClinicalShare.Application.UseCases.EmergencyAccess;

using ClinicalShare.Domain.Repositories;
using ClinicalShare.Application.DTOs.EmergencyAccess;

public class RotateEmergencyAccessUseCase(IEmergencyAccessRepository emergencyAccessRepository)
{
  public async Task<Guid> ExecuteAsync(RotateEmergencyAccessRequest request)
  {
    var emergencyAccess = await emergencyAccessRepository.GetByClinicalProfileIdAsync(request.ClinicalProfileId);
    if (emergencyAccess == null)
    {
      throw new KeyNotFoundException("Configuração de emergência não encontrada para este perfil.");
    }

    emergencyAccess.RotateAccess();

    await emergencyAccessRepository.UpdateAsync(emergencyAccess);
    return emergencyAccess.AccessGuid;
  }
}