namespace ClinicalShare.Domain.Entities;

using ClinicalShare.Domain.Enums;

public class User
{
  public Guid Id { get; private set; }
  public string Email { get; private set; } = null!;
  public string Password { get; private set; } = null!;
  public string Name { get; private set; } = null!;
  public string LastName { get; private set; } = null!;
  public Gender Gender { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  protected User() { } // exigência do Entity Framework Core.

  public User(string email, string hashedPassword, Gender gender, string name, string lastName)
  {
    if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Precisa preencher o Email");
    if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Precisa preencher o Nome");

    Id = Guid.NewGuid();
    Email = email.ToLowerInvariant();
    Password = hashedPassword;
    Name = name;
    Gender = gender;
    LastName = lastName;
    CreatedAt = DateTime.UtcNow;
    UpdatedAt = DateTime.UtcNow;
  }

  public void UpdatePersonalData(string name, string lastName, Gender gender)
  {
    Name = name;
    LastName = lastName;
    Gender = gender;
    UpdatedAt = DateTime.UtcNow;
  }
  public void UpdatePassword(string newPassword)
  {
    if (string.IsNullOrWhiteSpace(newPassword)) throw new ArgumentException("Precisa preencher a nova Senha");
    Password = newPassword;
    UpdatedAt = DateTime.UtcNow;
  }
}