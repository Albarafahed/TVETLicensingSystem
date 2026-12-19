using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{
    public sealed class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        public void Configure(EntityTypeBuilder<Certificate> builder)
        {
            builder.ToTable("Certificates");
            builder.HasKey(x => x.CertificateId);
            builder.Property(x => x.CertificateNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Score).HasColumnType("decimal(5,2)");
            builder.Property(x => x.GradeValuation).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ResultStatus).HasMaxLength(30).IsRequired();
            builder.HasIndex(x => x.CertificateNumber).IsUnique();
            builder.HasIndex(x => x.EnrollmentId).IsUnique();
            builder.HasOne(x => x.Enrollment)
                .WithOne(e => e.Certificate)
                .HasForeignKey<Certificate>(x => x.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
