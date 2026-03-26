namespace ClinicalShare.Application.UseCases.ClinicalProfile;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;

class CreateClinicalProfileUseCase(IClinicalProfileRepository clinicalProfile)
{
  private readonly IClinicalProfileRepository _clinicalProfileRepository = clinicalProfile;

  public async Task<Guid> ExecuteAsync(RegisterClinicalProfileRequest request)
  {
    // var UserIdExit = valida se existe;
    // if (!UserIdExist)
    // {
    //   throw new InvalidOperationException("Usuário não encontrado");
    // }

    var clinicalProfile = new ClinicalProfile(
      request.UserId,
      request.FullName,
      request.BloodType,
      request.EmergencyContactName,
      request.EmergencyContactPhone,
      request.Allergies,
      request.Medications,
      request.Surgeries
    );

    await _clinicalProfileRepository.AddAsync(clinicalProfile);
    return clinicalProfile.Id;
  }
}
