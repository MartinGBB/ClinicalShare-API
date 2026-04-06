namespace ClinicalShare.Application.DTOs.ClinicalProfile;

public record RegisterClinicalProfileRequest
{
  public Guid UserId { get; set; }
  public string BloodType { get; set; } = null!;
  public string EmergencyContactName { get; set; } = null!;
  public string EmergencyContactPhone { get; set; } = null!;
  public string? Allergies { get; set; }
  public string? Medications { get; set; }
  public string? Diseases { get; set; }
  public string? Surgeries { get; set; }
  // public string EmergencyPin { get; set; } = null!;
}
