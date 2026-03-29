namespace ClinicalShare.Domain.Services;

public interface IPasswordHasher
{
  string Hash(string password);
  bool Verify(string hash, string providedPassword);
}