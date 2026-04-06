namespace ClinicalShare.Application.UseCases.ClinicalProfile;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;

public class RegisterClinicalProfileUseCase(
  IClinicalProfileRepository clinicalProfileRepository,
  IUserRepository userRepository
)
{
  public async Task<Guid> ExecuteAsync(RegisterClinicalProfileRequest request)
  {
    var user = await userRepository.GetByIdAsync(request.UserId);
    if (user == null) throw new InvalidOperationException("Usuário não encontrado.");
    var fullName = $"{user.Name} {user.LastName}";

    var clinicalProfile = new ClinicalProfile(
      request.UserId,
      fullName,
      request.BloodType,
      request.EmergencyContactName,
      request.EmergencyContactPhone,
      request.Allergies,
      request.Diseases,
      request.Medications,
      request.Surgeries
    );

    await clinicalProfileRepository.AddAsync(clinicalProfile);
    return clinicalProfile.Id;
  }
}
