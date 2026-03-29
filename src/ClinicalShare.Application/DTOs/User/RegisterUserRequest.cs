using ClinicalShare.Domain.Enums;

namespace ClinicalShare.Application.DTOs.User;

public record RegisterUserRequest(
    string Email,
    string Password,
    string Name,
    string LastName,
    Gender Gender
);