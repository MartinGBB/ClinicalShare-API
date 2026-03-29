namespace ClinicalShare.Application.UseCases.EmergencyAccess;

using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Application.DTOs.EmergencyAccess;
using ClinicalShare.Domain.Services;

public class CreateEmergencyAccessUseCase(IEmergencyAccessRepository emergencyAccessRepository, IPasswordHasher passwordHasher)
{
  private readonly IEmergencyAccessRepository _emergencyAccessRepository = emergencyAccessRepository;
  private readonly IPasswordHasher _passwordHasher = passwordHasher;

  public async Task<Guid> ExecuteAsync(CreateEmergencyAccessRequest request)
  {
    if (!request.Pin.All(char.IsDigit))
    {
      throw new ArgumentException("O PIN deve conter apenas números.");
    }

    if (request.Pin.Length < 4 || request.Pin.Length > 6)
    {
      throw new InvalidOperationException("O PIN deve ter entre 4 e 6 dígitos.");
    }

    var hashedPin = _passwordHasher.Hash(request.Pin);

    var emergencyAccess = new EmergencyAccess(request.ClinicalProfileId, hashedPin);
    await _emergencyAccessRepository.AddAsync(emergencyAccess);
    return emergencyAccess.AccessGuid;
  }
}
