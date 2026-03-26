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
    return await context.Users.AnyAsync(u => u.Email.Equals(email, StringComparison.InvariantCultureIgnoreCase));
  }

  public async Task<bool> ExistsByIdAsync(Guid id)
  {
    return await context.Users.AnyAsync(u => u.Id == id);
  }
}