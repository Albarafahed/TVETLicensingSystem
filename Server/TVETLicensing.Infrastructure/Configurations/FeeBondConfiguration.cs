using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{
    public sealed class FeeBondConfiguration : IEntityTypeConfiguration<FeeBond>
    {
        public void Configure(EntityTypeBuilder<FeeBond> builder)
        {
            builder.ToTable("FeeBonds");
            builder.HasKey(x => x.FeeBondId);
            builder.Property(x => x.BondNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Description).HasMaxLength(300);
            builder.HasIndex(x => x.BondNumber).IsUnique();
            builder.HasOne(x => x.InstituteProgram)
                .WithMany(ip => ip.FeeBonds)
                .HasForeignKey(x => x.InstituteProgramId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
