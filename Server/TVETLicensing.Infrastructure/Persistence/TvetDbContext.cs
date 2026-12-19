using Microsoft.EntityFrameworkCore;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Infrastructure.Persistence;

public sealed class TvetDbContext(DbContextOptions<TvetDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Institute> Institutes => Set<Institute>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<TrainingProgram> TrainingPrograms => Set<TrainingProgram>();
    public DbSet<InstituteProgram> InstitutePrograms => Set<InstituteProgram>();
    public DbSet<Trainee> Trainees => Set<Trainee>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<FeeBond> FeeBonds => Set<FeeBond>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TvetDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
