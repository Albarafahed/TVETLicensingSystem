using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class TrainerRepository(TvetDbContext db) : ITrainerRepository
    {
        public async Task<IReadOnlyList<Trainer>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default)
        {
            var query = db.Trainers.AsNoTracking().Include(x => x.Institute).AsQueryable();
            if (instituteId.HasValue)
                query = query.Where(x => x.InstituteId == instituteId.Value);

            return await query.OrderBy(x => x.FullName).ToListAsync(cancellationToken);
        }

        public Task<Trainer?> GetByIdAsync(int trainerId, CancellationToken cancellationToken = default)
            => db.Trainers.Include(x => x.Institute).FirstOrDefaultAsync(x => x.TrainerId == trainerId, cancellationToken);

        public Task AddAsync(Trainer trainer, CancellationToken cancellationToken = default)
            => db.Trainers.AddAsync(trainer, cancellationToken).AsTask();

        public void Remove(Trainer trainer) => db.Trainers.Remove(trainer);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
