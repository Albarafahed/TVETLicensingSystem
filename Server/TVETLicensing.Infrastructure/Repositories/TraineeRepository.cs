using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class TraineeRepository(TvetDbContext db) : ITraineeRepository
    {
        public async Task<IReadOnlyList<Trainee>> GetAllAsync(CancellationToken cancellationToken = default)
            => await db.Trainees.AsNoTracking().OrderBy(x => x.FullName).ToListAsync(cancellationToken);

        public Task<Trainee?> GetByIdAsync(int traineeId, CancellationToken cancellationToken = default)
            => db.Trainees.FirstOrDefaultAsync(x => x.TraineeId == traineeId, cancellationToken);

        public Task<Trainee?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default)
            => db.Trainees.FirstOrDefaultAsync(x => x.NationalNo == nationalNo, cancellationToken);

        public Task AddAsync(Trainee trainee, CancellationToken cancellationToken = default)
            => db.Trainees.AddAsync(trainee, cancellationToken).AsTask();

        public void Remove(Trainee trainee) => db.Trainees.Remove(trainee);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
