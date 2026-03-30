namespace ClinicalShare.Infrastructure.Services;

using BCrypt.Net;
using ClinicalShare.Domain.Services;

public class BCryptPasswordHasher : IPasswordHasher
{
  public string Hash(string password)
  {
    return BCrypt.HashPassword(password, workFactor: 12);
  }

  public bool Verify(string hash, string providedPassword)
  {
    try
    {
      return BCrypt.Verify(providedPassword, hash);
    }
    catch (BcryptAuthenticationException)
    {
      return false;
    }
  }
}