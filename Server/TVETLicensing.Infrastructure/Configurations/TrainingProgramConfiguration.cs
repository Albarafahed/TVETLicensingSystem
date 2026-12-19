using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{
    public sealed class TrainingProgramConfiguration : IEntityTypeConfiguration<TrainingProgram>
    {
        public void Configure(EntityTypeBuilder<TrainingProgram> builder)
        {
            builder.ToTable("TrainingPrograms");
            builder.HasKey(x => x.ProgramId);
            builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
            builder.Property(x => x.ProgramType).HasMaxLength(50).IsRequired();
            builder.Property(x => x.DurationHours).HasColumnType("decimal(10,2)");
        }
    }
}
