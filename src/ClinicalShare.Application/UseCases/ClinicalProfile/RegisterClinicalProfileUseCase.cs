namespace ClinicalShare.Application.UseCases.ClinicalProfile;

using ClinicalShare.Application.DTOs.ClinicalProfile;
using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Domain.Services;

public class RegisterClinicalProfileUseCase(
  IClinicalProfileRepository clinicalProfileRepository,
  IUserRepository userRepository,
  IEmergencyAccessRepository emergencyAccessRepository,
  IPasswordHasher passwordHasher)
{
  public async Task<Guid> ExecuteAsync(RegisterClinicalProfileRequest request)
  {
    if (!request.EmergencyPin.All(char.IsDigit) || request.EmergencyPin.Length < 4 || request.EmergencyPin.Length > 6)
    {
      throw new ArgumentException("O PIN deve conter apenas números e ter entre 4 e 6 dígitos.");
    }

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

    var hashedPin = passwordHasher.Hash(request.EmergencyPin);
    var emergencyAccess = new EmergencyAccess(clinicalProfile.Id, hashedPin);

    await clinicalProfileRepository.AddAsync(clinicalProfile);
    await emergencyAccessRepository.AddAsync(emergencyAccess);

    return emergencyAccess.AccessGuid;
  }
}
