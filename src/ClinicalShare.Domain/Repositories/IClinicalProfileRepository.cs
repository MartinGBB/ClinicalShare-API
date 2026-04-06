namespace ClinicalShare.Domain.Repositories;

using ClinicalShare.Domain.Entities;

public interface IClinicalProfileRepository
{
  Task AddAsync(ClinicalProfile clinicalProfile);
  Task RemoveAsync(Guid Id);
  Task<ClinicalProfile?> GetByUserIdAsync(Guid userId);
  Task UpdateAsync(ClinicalProfile clinicalProfile);
  Task<ClinicalProfile?> GetByIdAsync(Guid Id);
}