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

        public Task<Institute?> GetByIdAsync(int instituteId, CancellationToken cancellationToken = default)
            => db.Institutes.FirstOrDefaultAsync(x => x.InstituteId == instituteId, cancellationToken);

        public Task<bool> LicenseNumberExistsAsync(string licenseNumber, int? excludeId = null, CancellationToken cancellationToken = default)
            => db.Institutes.AnyAsync(x => x.LicenseNumber == licenseNumber && (!excludeId.HasValue || x.InstituteId != excludeId.Value), cancellationToken);

        public Task AddAsync(Institute institute, CancellationToken cancellationToken = default)
            => db.Institutes.AddAsync(institute, cancellationToken).AsTask();

        public void Remove(Institute institute) => db.Institutes.Remove(institute);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
