using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Configurations
{

    public sealed class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.ToTable("Trainers");
            builder.HasKey(x => x.TrainerId);
            builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Qualification).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Phone).HasMaxLength(30);
            builder.HasOne(x => x.Institute)
                .WithMany(i => i.Trainers)
                .HasForeignKey(x => x.InstituteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
