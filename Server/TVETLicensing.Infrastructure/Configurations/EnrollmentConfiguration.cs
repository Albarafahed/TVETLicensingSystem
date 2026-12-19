using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{
    public sealed class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments");
            builder.HasKey(x => x.EnrollmentId);
            builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
            builder.Property(x => x.WithdrawalReason).HasMaxLength(250);
            builder.HasIndex(x => new { x.TraineeId, x.InstituteProgramId }).IsUnique();
            builder.HasOne(x => x.Trainee)
                .WithMany(t => t.Enrollments)
                .HasForeignKey(x => x.TraineeId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.InstituteProgram)
                .WithMany(ip => ip.Enrollments)
                .HasForeignKey(x => x.InstituteProgramId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
