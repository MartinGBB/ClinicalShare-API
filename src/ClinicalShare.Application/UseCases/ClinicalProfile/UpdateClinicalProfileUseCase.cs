namespace ClinicalShare.Application.UseCases.ClinicalProfile;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Domain.Repositories;

public class UpdateClinicalProfileUseCase(IClinicalProfileRepository clinicalProfileRepository)
{
    public async Task ExecuteAsync(Guid profileId, UpdateClinicalProfileRequest request)
    {
        var profile = await clinicalProfileRepository.GetByIdAsync(profileId);
        if (profile == null) throw new KeyNotFoundException("Perfil Clínico não encontrado.");

        profile.UpdateMedicalData(
            request.BloodType,
            request.Allergies,
            request.Medications,
            request.Diseases,
            request.Surgeries);

        await clinicalProfileRepository.UpdateAsync(profile);
    }
}