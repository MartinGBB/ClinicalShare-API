namespace ClinicalShare.Domain.Repositories;

using ClinicalShare.Domain.Entities;

public interface IUserRepository
{
  Task AddAsync(User user);
  Task<bool> ExistsByEmailAsync(string email);
  Task<User?> GetByEmailAsync(string email);
  Task<bool> ExistsByIdAsync(Guid id);
  Task<User?> GetByIdAsync(Guid id);
  Task RemoveAsync(Guid id);
  Task UpdateAsync(User user);
}
