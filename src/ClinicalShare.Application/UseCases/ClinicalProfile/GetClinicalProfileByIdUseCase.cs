namespace ClinicalShare.Application.UseCases.ClinicalProfile;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Domain.Repositories;

public class GetClinicalProfileDetailUseCase(
    IClinicalProfileRepository clinicalProfileRepository)
{
  public async Task<ClinicalProfileDetailResponse> ExecuteAsync(Guid clinicalProfileId)
  {
    if (clinicalProfileId == Guid.Empty)
      throw new ArgumentException("ID do perfil inválido.");

    var profile = await clinicalProfileRepository.GetByIdAsync(clinicalProfileId);

    if (profile == null)
    {
      throw new KeyNotFoundException("Ficha médica não encontrada.");
    }

    return new ClinicalProfileDetailResponse(
      profile.Id,
      profile.BloodType,
      profile.Allergies ?? "",
      profile.Medications ?? "",
      profile.Diseases ?? "",
      profile.Surgeries ?? "",
      profile.EmergencyContactName,
      profile.EmergencyContactPhone
    );
  }
}
