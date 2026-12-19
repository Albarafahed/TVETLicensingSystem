using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class FeeBondRepository(TvetDbContext db) : IFeeBondRepository
    {
        public async Task<IReadOnlyList<FeeBond>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default)
        {
            var query = db.FeeBonds.AsNoTracking()
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Institute)
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Program)
                .AsQueryable();

            if (instituteId.HasValue)
                query = query.Where(x => x.InstituteProgram.InstituteId == instituteId.Value);

            return await query.OrderByDescending(x => x.BondDate).ToListAsync(cancellationToken);
        }

        public Task<FeeBond?> GetByIdAsync(int feeBondId, CancellationToken cancellationToken = default)
            => db.FeeBonds
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Institute)
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Program)
                .FirstOrDefaultAsync(x => x.FeeBondId == feeBondId, cancellationToken);

        public Task<bool> BondNumberExistsAsync(string bondNumber, int? excludeFeeBondId = null, CancellationToken cancellationToken = default)
            => db.FeeBonds.AnyAsync(x => x.BondNumber == bondNumber && (!excludeFeeBondId.HasValue || x.FeeBondId != excludeFeeBondId.Value), cancellationToken);

        public Task AddAsync(FeeBond bond, CancellationToken cancellationToken = default)
            => db.FeeBonds.AddAsync(bond, cancellationToken).AsTask();

        public void Remove(FeeBond bond) => db.FeeBonds.Remove(bond);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
