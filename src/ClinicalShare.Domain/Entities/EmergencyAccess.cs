namespace ClinicalShare.Domain.Entities;

public class EmergencyAccess
{
  public Guid Id { get; private set; }
  public Guid ClinicalProfileId { get; private set; }
  public Guid AccessGuid { get; private set; }
  public string PinHash { get; private set; } = null!;
  public bool IsActive { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime LastRotationAt { get; private set; }

  protected EmergencyAccess() { }

  public EmergencyAccess(Guid clinicalProfileId, string pinHash)
  {
    if (clinicalProfileId == Guid.Empty) throw new ArgumentException("ID do perfil clínico inválido");
    if (string.IsNullOrWhiteSpace(pinHash)) throw new ArgumentException("O Hash do PIN é obrigatório");

    Id = Guid.NewGuid();
    ClinicalProfileId = clinicalProfileId;
    AccessGuid = Guid.NewGuid();
    PinHash = pinHash;
    IsActive = true;
    CreatedAt = DateTime.UtcNow;
    LastRotationAt = DateTime.UtcNow;
  }

  public void RotateAccess()
  {
    AccessGuid = Guid.NewGuid();
    LastRotationAt = DateTime.UtcNow;
  }
}