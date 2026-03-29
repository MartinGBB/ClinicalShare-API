namespace ClinicalShare.Application.UseCases.ClinicalProfile;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;

public class RegisterClinicalProfileUseCase(IClinicalProfileRepository clinicalProfile, IUserRepository userRepository)
{
  private readonly IClinicalProfileRepository _clinicalProfileRepository = clinicalProfile;
  private readonly IUserRepository _userRepository = userRepository;
  public async Task<Guid> ExecuteAsync(RegisterClinicalProfileRequest request)
  {
    var UserExist = await _userRepository.ExistsByIdAsync(request.UserId);
    if (!UserExist)
    {
      throw new InvalidOperationException("Usuário não encontrado");
    }

    var userData = await _userRepository.GetByIdAsync(request.UserId);
    var fullName = $"{userData!.Name} {userData.LastName}";

    var clinicalProfile = new ClinicalProfile(
      request.UserId,
      fullName,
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
