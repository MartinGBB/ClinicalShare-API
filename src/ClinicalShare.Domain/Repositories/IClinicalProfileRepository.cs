namespace ClinicalShare.Domain.Repositories;

using ClinicalShare.Domain.Entities;

public interface IClinicalProfileRepository
{
  Task AddAsync(ClinicalProfile clinicalProfile);
  Task RemoveAsync(Guid Id);
}