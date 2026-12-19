using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class InstituteProgramRepository(TvetDbContext db) : IInstituteProgramRepository
    {
        public async Task<IReadOnlyList<InstituteProgram>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default)
        {
            var query = db.InstitutePrograms.AsNoTracking()
                .Include(x => x.Institute)
                .Include(x => x.Program)
                .AsQueryable();

            if (instituteId.HasValue)
                query = query.Where(x => x.InstituteId == instituteId.Value);

            return await query.OrderBy(x => x.Institute.Name).ThenBy(x => x.Program.Name).ToListAsync(cancellationToken);
        }

        public Task<InstituteProgram?> GetByIdAsync(int instituteProgramId, CancellationToken cancellationToken = default)
            => db.InstitutePrograms
                .Include(x => x.Institute)
                .Include(x => x.Program)
                .FirstOrDefaultAsync(x => x.InstituteProgramId == instituteProgramId, cancellationToken);

        public Task<bool> ExistsPairAsync(int instituteId, int programId, CancellationToken cancellationToken = default)
            => db.InstitutePrograms.AnyAsync(x => x.InstituteId == instituteId && x.ProgramId == programId, cancellationToken);

        public Task AddAsync(InstituteProgram entity, CancellationToken cancellationToken = default)
            => db.InstitutePrograms.AddAsync(entity, cancellationToken).AsTask();

        public void Remove(InstituteProgram entity) => db.InstitutePrograms.Remove(entity);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
