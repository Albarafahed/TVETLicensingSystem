using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class CertificateRepository(TvetDbContext db) : ICertificateRepository
    {
        public async Task<IReadOnlyList<Certificate>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default)
        {
            var query = db.Certificates.AsNoTracking()
                .Include(x => x.Enrollment).ThenInclude(e => e.Trainee)
                .Include(x => x.Enrollment).ThenInclude(e => e.InstituteProgram).ThenInclude(ip => ip.Institute)
                .Include(x => x.Enrollment).ThenInclude(e => e.InstituteProgram).ThenInclude(ip => ip.Program)
                .AsQueryable();

            if (instituteId.HasValue)
                query = query.Where(x => x.Enrollment.InstituteProgram.InstituteId == instituteId.Value);
            if (traineeId.HasValue)
                query = query.Where(x => x.Enrollment.TraineeId == traineeId.Value);

            return await query.OrderByDescending(x => x.CertificateId).ToListAsync(cancellationToken);
        }

        public Task<Certificate?> GetByIdAsync(int certificateId, CancellationToken cancellationToken = default)
            => db.Certificates
                .Include(x => x.Enrollment).ThenInclude(e => e.Trainee)
                .Include(x => x.Enrollment).ThenInclude(e => e.InstituteProgram).ThenInclude(ip => ip.Institute)
                .Include(x => x.Enrollment).ThenInclude(e => e.InstituteProgram).ThenInclude(ip => ip.Program)
                .FirstOrDefaultAsync(x => x.CertificateId == certificateId, cancellationToken);

        public Task<Certificate?> GetByNumberAsync(string certificateNumber, CancellationToken cancellationToken = default)
            => db.Certificates
                .Include(x => x.Enrollment).ThenInclude(e => e.Trainee)
                .Include(x => x.Enrollment).ThenInclude(e => e.InstituteProgram).ThenInclude(ip => ip.Institute)
                .Include(x => x.Enrollment).ThenInclude(e => e.InstituteProgram).ThenInclude(ip => ip.Program)
                .FirstOrDefaultAsync(x => x.CertificateNumber == certificateNumber, cancellationToken);

        public Task<Certificate?> GetByEnrollmentIdAsync(int enrollmentId, CancellationToken cancellationToken = default)
            => db.Certificates.FirstOrDefaultAsync(x => x.EnrollmentId == enrollmentId, cancellationToken);

        public Task AddAsync(Certificate certificate, CancellationToken cancellationToken = default)
            => db.Certificates.AddAsync(certificate, cancellationToken).AsTask();

        public void Remove(Certificate certificate) => db.Certificates.Remove(certificate);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
