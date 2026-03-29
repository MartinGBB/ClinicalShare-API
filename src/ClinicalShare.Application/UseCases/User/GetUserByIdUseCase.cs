namespace ClinicalShare.Application.UseCases.User;

using ClinicalShare.Domain.Repositories;
using ClinicalShare.Application.DTOs.User;

public class GetUserByIdUseCase(IUserRepository userRepository)
{
  private readonly IUserRepository _userRepository = userRepository;

  public async Task<UserResponse> ExecuteAsync(Guid id)
  {
    var user = await _userRepository.GetByIdAsync(id);

    if (user == null)
    {
      throw new KeyNotFoundException("Usuário não encontrado");
    }

    return new UserResponse(
      user.Id,
      user.Email,
      user.Name,
      user.LastName,
      user.Gender,
      user.CreatedAt
    );

  }
}
