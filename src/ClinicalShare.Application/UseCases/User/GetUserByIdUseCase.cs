namespace ClinicalShare.Application.UseCases.User;

using ClinicalShare.Domain.Repositories;
using ClinicalShare.Application.DTOs.User;

public class GetUserByIdUseCase(
  IUserRepository userRepository,
  IClinicalProfileRepository clinicalProfileRepository,
  IEmergencyAccessRepository emergencyAccessRepository
  )
{
  public async Task<UserResponse> ExecuteAsync(Guid id)
  {
    var user = await userRepository.GetByIdAsync(id);

    if (user == null)
    {
      throw new KeyNotFoundException("Usuário não encontrado");
    }
    var (onboardingStep, clinicalProfileId, accessGuid) = await DetermineOnboardingStepAsync(id);

    return new UserResponse(
      user.Id,
      user.Email,
      user.Name,
      user.LastName,
      user.Gender,
      onboardingStep,
      clinicalProfileId,
      accessGuid,
      user.CreatedAt
    );
  }

  private async Task<(string Step, Guid? ProfileId, Guid? AccessGuid)> DetermineOnboardingStepAsync(Guid userId)
  {
    var clinicalData = await clinicalProfileRepository.GetByUserIdAsync(userId);

    if (clinicalData == null)
    {
      return ("PENDING_CLINICAL", null, null);
    }

    var profileId = clinicalData.Id;

    var emergencyAccess = await emergencyAccessRepository.GetByClinicalProfileIdAsync(profileId);

    if (emergencyAccess == null)
    {
      return ("PENDING_PIN", profileId, null);
    }

    return ("COMPLETED", profileId, emergencyAccess.AccessGuid);
  }
}
