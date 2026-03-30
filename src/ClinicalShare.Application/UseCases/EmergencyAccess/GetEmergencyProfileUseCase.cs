namespace ClinicalShare.Application.UseCases.EmergencyAccess;

using ClinicalShare.Application.DTOs.EmergencyAccess;
using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Domain.Services;

public class GetEmergencyProfileUseCase(
    IEmergencyAccessRepository emergencyAccessRepository,
    IClinicalProfileRepository clinicalProfileRepository,
    IPasswordHasher passwordHasher)
{
  public async Task<EmergencyProfileResponse> ExecuteAsync(ValidateEmergencyAccessRequest request)
  {
    var access = await emergencyAccessRepository.GetByAccessGuidAsync(request.AccessGuid);
    if (access == null || !access.IsActive)
    {
      throw new UnauthorizedAccessException("QR Code inválido ou inativo.");
    }

    if (!passwordHasher.Verify(access.PinHash, request.Pin))
    {
      throw new UnauthorizedAccessException("PIN incorreto. Acesso negado.");
    }

    var profile = await clinicalProfileRepository.GetByIdAsync(access.ClinicalProfileId);
    if (profile == null)
    {
      throw new KeyNotFoundException("Ficha médica não encontrada.");
    }

    return new EmergencyProfileResponse(
      profile.FullName,
      profile.BloodType,
      string.IsNullOrWhiteSpace(profile.Allergies) ? "Nenhuma" : profile.Allergies,
      string.IsNullOrWhiteSpace(profile.Medications) ? "Nenhum" : profile.Medications,
      string.IsNullOrWhiteSpace(profile.Diseases) ? "Nenhuma" : profile.Diseases,
      string.IsNullOrWhiteSpace(profile.Surgeries) ? "Nenhuma" : profile.Surgeries,
      profile.EmergencyContactName,
      profile.EmergencyContactPhone
    );
  }
}