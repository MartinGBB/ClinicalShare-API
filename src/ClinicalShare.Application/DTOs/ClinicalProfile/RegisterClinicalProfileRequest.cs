namespace ClinicalShare.Application.DTOs.ClinicalProfile;

public record RegisterClinicalProfileRequest
{
  public Guid UserId { get; set; }
  public string FullName { get; set; } = null!;
  public string BloodType { get; set; } = null!;
  public string EmergencyContactName { get; set; } = null!;
  public string EmergencyContactPhone { get; set; } = null!;
  public string? Allergies { get; set; }
  public string? Medications { get; set; }
  public string? Surgeries { get; set; }
}
