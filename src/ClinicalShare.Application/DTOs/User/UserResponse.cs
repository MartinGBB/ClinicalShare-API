using ClinicalShare.Domain.Enums;

namespace ClinicalShare.Application.DTOs.User;

public record UserResponse(
  Guid Id,
  string Email,
  string Name,
  string LastName,
  Gender Gender,
  string OnboardingStep,
  Guid? ClinicalProfileId,
  Guid? AccessGuid,
  DateTime CreatedAt
);
