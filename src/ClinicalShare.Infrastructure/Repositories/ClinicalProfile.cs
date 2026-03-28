namespace ClinicalShare.Infrastructure.Repositories;

using System.Threading.Tasks;
using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class ClinicalProfileRepository(AppDbContext context) : IClinicalProfileRepository
{
  public async Task AddAsync(ClinicalProfile clinicalProfile)
  {
    await context.ClinicalProfile.AddAsync(clinicalProfile);
    await context.SaveChangesAsync();
  }

  public async Task RemoveAsync(Guid Id)
  {
    await context.ClinicalProfile
      .Where(cp => cp.Id == Id)
      .ExecuteDeleteAsync();
  }
}
