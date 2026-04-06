namespace ClinicalShare.Application.DTOs.EmergencyAccess;

public record EmergencyProfileResponse(
    string FullName,
    string BloodType,
    string Allergies,
    string Medications,
    string Diseases,
    string Surgeries,
    string EmergencyContactName,
    string EmergencyContactPhone
);