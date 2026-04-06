namespace ClinicalShare.Infrastructure.Repositories;

using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class UserRepository(AppDbContext context) : IUserRepository
{
  public async Task AddAsync(User user)
  {
    await context.Users.AddAsync(user);
    await context.SaveChangesAsync();
  }

  public async Task<bool> ExistsByEmailAsync(string email)
  {
    var normalizedEmail = email.ToLowerInvariant();
    return await context.Users.AnyAsync(u => u.Email == normalizedEmail);
  }

  public async Task<bool> ExistsByIdAsync(Guid id)
  {
    return await context.Users.AnyAsync(u => u.Id == id);
  }

  public async Task<User?> GetByEmailAsync(string email)
  {
    return await context.Users.FirstOrDefaultAsync(ue => ue.Email == email);
  }

  public async Task<User?> GetByIdAsync(Guid id)
  {
    return await context.Users.FirstOrDefaultAsync(u => u.Id == id);
  }

  public async Task RemoveAsync(Guid id)
  {
    await context.Users
      .Where(u => u.Id == id)
      .ExecuteDeleteAsync();
  }

  public async Task UpdateAsync(User user)
  {
    context.Users.Update(user);
    await context.SaveChangesAsync();
  }
}
