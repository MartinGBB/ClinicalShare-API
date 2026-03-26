namespace ClinicalShare.Infrastructure.Services;

using ClinicalShare.Domain.Services;

public class BCryptPasswordHasher : IPasswordHasher
{
  public string Hash(string password)
  {
    return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
  }
}