using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class TrainingProgramRepository(TvetDbContext db) : ITrainingProgramRepository
    {
        public async Task<IReadOnlyList<TrainingProgram>> GetAllAsync(CancellationToken cancellationToken = default)
            => await db.TrainingPrograms.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

        public Task<TrainingProgram?> GetByIdAsync(int programId, CancellationToken cancellationToken = default)
            => db.TrainingPrograms.FirstOrDefaultAsync(x => x.ProgramId == programId, cancellationToken);

        public Task AddAsync(TrainingProgram program, CancellationToken cancellationToken = default)
            => db.TrainingPrograms.AddAsync(program, cancellationToken).AsTask();

        public void Remove(TrainingProgram program) => db.TrainingPrograms.Remove(program);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
