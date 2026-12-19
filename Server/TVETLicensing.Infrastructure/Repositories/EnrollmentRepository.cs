using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class EnrollmentRepository(TvetDbContext db) : IEnrollmentRepository
    {
        public async Task<IReadOnlyList<Enrollment>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default)
        {
            var query = db.Enrollments.AsNoTracking()
                .Include(x => x.Trainee)
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Institute)
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Program)
                .AsQueryable();

            if (instituteId.HasValue)
                query = query.Where(x => x.InstituteProgram.InstituteId == instituteId.Value);
            if (traineeId.HasValue)
                query = query.Where(x => x.TraineeId == traineeId.Value);

            return await query.OrderByDescending(x => x.EnrollmentId).ToListAsync(cancellationToken);
        }

        public Task<Enrollment?> GetByIdAsync(int enrollmentId, CancellationToken cancellationToken = default)
            => db.Enrollments
                .Include(x => x.Trainee)
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Institute)
                .Include(x => x.InstituteProgram).ThenInclude(ip => ip.Program)
                .FirstOrDefaultAsync(x => x.EnrollmentId == enrollmentId, cancellationToken);

        public Task<bool> ExistsPairAsync(int traineeId, int instituteProgramId, int? excludeEnrollmentId = null, CancellationToken cancellationToken = default)
            => db.Enrollments.AnyAsync(x => x.TraineeId == traineeId && x.InstituteProgramId == instituteProgramId
                                            && (!excludeEnrollmentId.HasValue || x.EnrollmentId != excludeEnrollmentId.Value), cancellationToken);

        public Task AddAsync(Enrollment enrollment, CancellationToken cancellationToken = default)
            => db.Enrollments.AddAsync(enrollment, cancellationToken).AsTask();

        public void Remove(Enrollment enrollment) => db.Enrollments.Remove(enrollment);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
