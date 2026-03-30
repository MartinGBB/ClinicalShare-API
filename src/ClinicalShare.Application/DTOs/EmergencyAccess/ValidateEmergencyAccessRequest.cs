namespace ClinicalShare.Application.DTOs.EmergencyAccess;

public record ValidateEmergencyAccessRequest(Guid AccessGuid, string Pin);