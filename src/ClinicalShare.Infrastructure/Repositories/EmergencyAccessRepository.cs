namespace ClinicalShare.Infrastructure.Repositories;

using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class EmergencyAccessRepository(AppDbContext context) : IEmergencyAccessRepository
{
  public async Task AddAsync(EmergencyAccess emergencyAccess)
  {
    await context.EmergencyAccess.AddAsync(emergencyAccess);
    await context.SaveChangesAsync();
  }

  public async Task RemoveAsync(Guid Id)
  {
    await context.EmergencyAccess
    .Where(ea => ea.Id == Id)
    .ExecuteDeleteAsync();
  }

  public async Task<EmergencyAccess?> GetByClinicalProfileIdAsync(Guid clinicalProfileId)
  {
    return await context.EmergencyAccess
      .FirstOrDefaultAsync(ea => ea.ClinicalProfileId == clinicalProfileId);
  }

  public async Task UpdateAsync(EmergencyAccess emergencyAccess)
  {
    context.EmergencyAccess.Update(emergencyAccess);
    await context.SaveChangesAsync();
  }

  public async Task<EmergencyAccess?> GetByAccessGuidAsync(Guid accessGuid)
  {
    return await context.EmergencyAccess
      .FirstOrDefaultAsync(ea => ea.AccessGuid == accessGuid);
  }
}