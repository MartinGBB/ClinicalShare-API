namespace ClinicalShare.Domain.Entities;

public class ClinicalProfile
{
  public Guid Id { get; private set; }
  public Guid UserId { get; private set; }
  public string FullName { get; private set; } = null!;
  public string BloodType { get; private set; } = null!;
  public string? Allergies { get; private set; }
  public string? Medications { get; private set; }
  public string? Surgeries { get; private set; }
  public string? Diseases { get; private set; }
  public string EmergencyContactName { get; private set; } = null!;
  public string EmergencyContactPhone { get; private set; } = null!;
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  protected ClinicalProfile() { }

  public ClinicalProfile(
    Guid userId,
    string fullName,
    string bloodType,
    string emergencyContactName,
    string emergencyContactPhone,
    string? allergies = null,
    string? diseases = null,
    string? medications = null,
    string? surgeries = null
    )
  {
    if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Falha ao processar nome");
    if (string.IsNullOrWhiteSpace(bloodType)) throw new ArgumentException("Tipo de sangue é obrigatorio");
    if (string.IsNullOrWhiteSpace(emergencyContactName)) throw new ArgumentException("Deve fornecer o nome do contato de emergência");
    if (string.IsNullOrWhiteSpace(emergencyContactPhone)) throw new ArgumentException("Deve fornecer o número de contato de emergência");

    Id = Guid.NewGuid();
    UserId = userId;
    FullName = fullName;
    BloodType = bloodType;
    Allergies = allergies;
    Medications = medications;
    Surgeries = surgeries;
    Diseases = diseases;
    EmergencyContactName = emergencyContactName;
    EmergencyContactPhone = emergencyContactPhone;
    CreatedAt = DateTime.UtcNow;
    UpdatedAt = DateTime.UtcNow;
  }

  public void UpdateMedicalData(
      string bloodType,
      string allergies,
      string medications,
      string diseases,
      string surgeries)
  {
    BloodType = bloodType;
    Allergies = allergies;
    Medications = medications;
    Diseases = diseases;
    Surgeries = surgeries;
    UpdatedAt = DateTime.UtcNow;
  }

  public void UpdateFullName(string fullName)
  {
    FullName = fullName;
  }
  public void UpdateEmergencyContacts(string contactName, string contactPhone)
  {
    EmergencyContactName = contactName;
    EmergencyContactPhone = contactPhone;
    UpdatedAt = DateTime.UtcNow;
  }
}