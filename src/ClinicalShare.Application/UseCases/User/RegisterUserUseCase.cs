namespace ClinicalShare.Application.UseCases.User;

using ClinicalShare.Application.DTOs.User;
using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Domain.Services;

public class RegisterUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher)
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;

    public async Task<Guid> ExecuteAsync(RegisterUserRequest request)
    {
        var emailInUse = await _userRepository.ExistsByEmailAsync(request.Email);

        if (emailInUse)
        {
            throw new InvalidOperationException("Este e-mail já está em uso.");
        }

        var hashedPassword = _passwordHasher.Hash(request.Password);

        var user = new User(request.Email, hashedPassword, request.Gender, request.Name, request.LastName);
        await _userRepository.AddAsync(user);
        return user.Id;
    }
}
