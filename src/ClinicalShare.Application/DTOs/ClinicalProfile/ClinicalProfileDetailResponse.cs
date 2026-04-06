namespace ClinicalShare.Application.DTOs.ClinicalProfile;

public record ClinicalProfileDetailResponse(
  Guid Id,
  string BloodType,
  string Allergies,
  string Medications,
  string Diseases,
  string Surgeries,
  string EmergencyContactName,
  string EmergencyContactPhone
);
