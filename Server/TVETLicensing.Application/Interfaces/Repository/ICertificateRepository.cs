using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface ICertificateRepository
    {
        Task<IReadOnlyList<Certificate>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default);
        Task<Certificate?> GetByIdAsync(int certificateId, CancellationToken cancellationToken = default);
        Task<Certificate?> GetByNumberAsync(string certificateNumber, CancellationToken cancellationToken = default);
        Task<Certificate?> GetByEnrollmentIdAsync(int enrollmentId, CancellationToken cancellationToken = default);
        Task AddAsync(Certificate certificate, CancellationToken cancellationToken = default);
        void Remove(Certificate certificate);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
