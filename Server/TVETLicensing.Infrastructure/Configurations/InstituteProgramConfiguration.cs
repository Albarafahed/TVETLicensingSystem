using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{
    public sealed class InstituteProgramConfiguration : IEntityTypeConfiguration<InstituteProgram>
    {
        public void Configure(EntityTypeBuilder<InstituteProgram> builder)
        {
            builder.ToTable("InstitutePrograms");
            builder.HasKey(x => x.InstituteProgramId);
            builder.HasIndex(x => new { x.InstituteId, x.ProgramId }).IsUnique();
            builder.HasOne(x => x.Institute)
                .WithMany(i => i.InstitutePrograms)
                .HasForeignKey(x => x.InstituteId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Program)
                .WithMany(p => p.InstitutePrograms)
                .HasForeignKey(x => x.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
