namespace ClinicalShare.Application.UseCases.Auth;

using ClinicalShare.Application.DTOs.Auth;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Domain.Services;

public class LoginUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator)
{
  public async Task<LoginResponse> ExecuteAsync(LoginRequest request)
  {
    var user = await userRepository.GetByEmailAsync(request.Email);
    if (user == null)
      throw new UnauthorizedAccessException("E-mail ou senha incorretos.");

    if (!passwordHasher.Verify(user.Password, request.Password))
      throw new UnauthorizedAccessException("E-mail ou senha incorretos.");

    var token = tokenGenerator.GenerateToken(user);

    return new LoginResponse(token, user.Id, user.Name);
  }
}