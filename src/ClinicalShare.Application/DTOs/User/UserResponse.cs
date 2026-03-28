namespace ClinicalShare.Application.DTOs.User;

public record UserResponse(
  Guid Id,
  string Email,
  string Name,
  string LastName,
  DateTime CreatedAt
);
