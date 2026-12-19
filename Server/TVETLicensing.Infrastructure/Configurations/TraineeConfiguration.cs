using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{
    public sealed class TraineeConfiguration : IEntityTypeConfiguration<Trainee>
    {
        public void Configure(EntityTypeBuilder<Trainee> builder)
        {
            builder.ToTable("Trainees");
            builder.HasKey(x => x.TraineeId);
            builder.Property(x => x.NationalNo).HasMaxLength(50);
            builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Address).HasMaxLength(250);
            builder.Property(x => x.Phone).HasMaxLength(30);
            builder.HasIndex(x => x.NationalNo).IsUnique().HasFilter("[NationalNo] IS NOT NULL");
        }
    }
}
