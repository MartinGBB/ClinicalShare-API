namespace ClinicalShare.Domain.Repositories;

using ClinicalShare.Domain.Entities;

public interface IEmergencyAccessRepository
{
  Task AddAsync(EmergencyAccess emergencyAccess);
  Task RemoveAsync(Guid id);
  Task UpdateAsync(EmergencyAccess emergencyAccess);
  Task<EmergencyAccess?> GetByClinicalProfileIdAsync(Guid clinicalProfileId);
  Task<EmergencyAccess?> GetByAccessGuidAsync(Guid accessGuid);
}