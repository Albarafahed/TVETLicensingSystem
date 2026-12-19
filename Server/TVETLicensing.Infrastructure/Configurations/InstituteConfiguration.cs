using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{
    public sealed class InstituteConfiguration : IEntityTypeConfiguration<Institute>
    {
        public void Configure(EntityTypeBuilder<Institute> builder)
        {
            builder.ToTable("Institutes");
            builder.HasKey(x => x.InstituteId);
            builder.Property(x => x.LicenseNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
            builder.Property(x => x.ManagerName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Address).HasMaxLength(250);
            builder.Property(x => x.Phone).HasMaxLength(30);
            builder.Property(x => x.Notes).HasMaxLength(500);
            builder.HasIndex(x => x.LicenseNumber).IsUnique();
        }
    }
}
