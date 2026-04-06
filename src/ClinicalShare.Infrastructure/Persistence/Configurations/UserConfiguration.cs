namespace ClinicalShare.Infrastructure.Persistence.Configurations;

using ClinicalShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.ToTable("users");

		builder.HasKey(u => u.Id);

		builder.Property(u => u.Email)
				.IsRequired()
				.HasMaxLength(150);

		builder.HasIndex(u => u.Email)
				.IsUnique();

		builder.Property(u => u.Gender)
				.IsRequired()
				.HasConversion<string>()
				.HasMaxLength(1);

		builder.Property(u => u.Name)
				.IsRequired()
				.HasMaxLength(20);

		builder.Property(u => u.LastName)
				.IsRequired()
				.HasMaxLength(20);

		builder.Property(u => u.Password)
				.IsRequired();
	}
}