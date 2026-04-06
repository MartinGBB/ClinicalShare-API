namespace ClinicalShare.Application.UseCases.User;

using ClinicalShare.Application.DTOs.User;
using ClinicalShare.Domain.Repositories;

public class UpdatePersonalDataUseCase(
    IUserRepository userRepository,
    IClinicalProfileRepository clinicalProfileRepository)
{
  public async Task ExecuteAsync(Guid userId, UpdatePersonalDataRequest request)
  {
    var user = await userRepository.GetByIdAsync(userId);
    if (user == null) throw new KeyNotFoundException("Usuário não encontrado.");

    user.UpdatePersonalData(request.Name, request.LastName, request.Gender);
    await userRepository.UpdateAsync(user);

    var profile = await clinicalProfileRepository.GetByUserIdAsync(userId);
    if (profile != null)
    {
      profile.UpdateFullName($"{request.Name} {request.LastName}");
      profile.UpdateEmergencyContacts(request.EmergencyContactName, request.EmergencyContactPhone);

      await clinicalProfileRepository.UpdateAsync(profile);
    }
  }
}