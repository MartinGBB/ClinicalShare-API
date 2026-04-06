using ClinicalShare.Domain.Entities;

namespace ClinicalShare.Domain.Services;

public interface ITokenGenerator
{
  string GenerateToken(User user);
}