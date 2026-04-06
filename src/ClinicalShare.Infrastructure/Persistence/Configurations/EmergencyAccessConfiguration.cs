namespace ClinicalShare.Infrastructure.Persistence.Configurations;

using ClinicalShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class EmergencyAccessConfiguration : IEntityTypeConfiguration<EmergencyAccess>
{
  public void Configure(EntityTypeBuilder<EmergencyAccess> builder)
  {
    builder.ToTable("emergency_access");

    builder.HasKey(ea => ea.Id);

    builder.HasOne<ClinicalProfile>()
      .WithOne()
      .HasForeignKey<EmergencyAccess>(ea => ea.ClinicalProfileId)
      .IsRequired();

    builder.Property(ea => ea.PinHash)
      .IsRequired();

    builder.Property(ea => ea.AccessGuid)
      .IsRequired();

    builder.HasIndex(ea => ea.AccessGuid).IsUnique();

    builder.Property(ea => ea.IsActive);
  }
}