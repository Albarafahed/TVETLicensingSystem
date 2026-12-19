using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class InstituteRepository(TvetDbContext db) : IInstituteRepository
    {
        public async Task<IReadOnlyList<Institute>> GetAllAsync(CancellationToken cancellationToken = default)
            => await db.Institutes.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

        public async Task<Institute?> GetByIdAsync(int instituteId, CancellationToken cancellationToken = default)
            => await db.Institutes.FindAsync(instituteId, cancellationToken);

        public async Task<bool> LicenseNumberExistsAsync(string licenseNumber, int? excludeId = null, CancellationToken cancellationToken = default)
            => await db.Institutes.AnyAsync(x => x.LicenseNumber == licenseNumber && (!excludeId.HasValue || x.InstituteId != excludeId.Value), cancellationToken);

        public async Task AddAsync(Institute institute, CancellationToken cancellationToken = default)
            => await db.Institutes.AddAsync(institute, cancellationToken);

        public void Remove(Institute institute) => db.Institutes.Remove(institute);

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => await db.SaveChangesAsync(cancellationToken);
    }
}
