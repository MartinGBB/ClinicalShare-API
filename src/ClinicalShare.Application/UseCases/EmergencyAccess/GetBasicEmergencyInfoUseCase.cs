namespace ClinicalShare.Application.UseCases.EmergencyAccess;

using ClinicalShare.Application.DTOs.EmergencyAccess;
using ClinicalShare.Domain.Repositories;

public class GetBasicEmergencyInfoUseCase(
    IEmergencyAccessRepository emergencyAccessRepository,
    IClinicalProfileRepository clinicalProfileRepository)
{
  public async Task<EmergencyBasicInfoResponse> ExecuteAsync(Guid accessGuid)
  {
    var access = await emergencyAccessRepository.GetByAccessGuidAsync(accessGuid);

    if (access == null || !access.IsActive)
      throw new KeyNotFoundException("QR Code inválido ou inativo.");

    var profile = await clinicalProfileRepository.GetByIdAsync(access.ClinicalProfileId);
    if (profile == null)
      throw new KeyNotFoundException("Perfil não encontrado.");

    return new EmergencyBasicInfoResponse(profile.FullName, access.AccessGuid);
  }
}