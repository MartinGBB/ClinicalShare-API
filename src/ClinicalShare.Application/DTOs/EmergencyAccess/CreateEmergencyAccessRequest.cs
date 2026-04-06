namespace ClinicalShare.Application.DTOs.EmergencyAccess;

public record CreateEmergencyAccessRequest(Guid ClinicalProfileId, string Pin);
