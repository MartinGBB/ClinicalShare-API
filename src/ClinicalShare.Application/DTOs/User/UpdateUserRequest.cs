using ClinicalShare.Domain.Enums;

namespace ClinicalShare.Application.DTOs.User;

public record UpdatePersonalDataRequest(
    string Name,
    string LastName,
    Gender Gender,
    string EmergencyContactName,
    string EmergencyContactPhone
);