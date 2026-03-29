namespace ClinicalShare.Application.DTOs.ClinicalProfile;

public record UpdateClinicalProfileRequest(
    string BloodType,
    string Allergies,
    string Medications,
    string Diseases,
    string Surgeries
);