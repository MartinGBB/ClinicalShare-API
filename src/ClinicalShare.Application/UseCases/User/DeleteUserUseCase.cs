namespace ClinicalShare.Application.UseCases.User;

using ClinicalShare.Domain.Repositories;

public class DeleteUserUseCase(IUserRepository userRepository)
{
  public async Task ExecuteAsync(Guid id)
  {
    var userExists = await userRepository.ExistsByIdAsync(id);
    if (!userExists)
    {
      throw new KeyNotFoundException("Usuário não encontrado.");
    }

    await userRepository.RemoveAsync(id);
  }
}