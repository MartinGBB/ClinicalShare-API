namespace ClinicalShare.Infrastructure.Persistence.Configurations;

using ClinicalShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ClinicalProfileConfiguration : IEntityTypeConfiguration<ClinicalProfile>
{
  public void Configure(EntityTypeBuilder<ClinicalProfile> builder)
  {
    builder.ToTable("clinical_profile");

    builder.HasKey(cp => cp.Id);

    builder.HasOne<User>()
      .WithOne()
      .HasForeignKey<ClinicalProfile>(cp => cp.UserId)
      .IsRequired();

    builder.Property(cp => cp.FullName)
        .IsRequired()
        .HasMaxLength(200);

    builder.Property(cp => cp.BloodType)
        .IsRequired()
        .HasMaxLength(3);

    builder.Property(cp => cp.Allergies);

    builder.Property(cp => cp.Diseases);

    builder.Property(cp => cp.Medications);

    builder.Property(cp => cp.Surgeries);

    builder.Property(cp => cp.EmergencyContactName)
        .IsRequired()
        .HasMaxLength(150);

    builder.Property(cp => cp.EmergencyContactPhone)
        .IsRequired()
        .HasMaxLength(150);
  }
}