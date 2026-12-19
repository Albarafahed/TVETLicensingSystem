using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface IEnrollmentRepository
    {
        Task<IReadOnlyList<Enrollment>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default);
        Task<Enrollment?> GetByIdAsync(int enrollmentId, CancellationToken cancellationToken = default);
        Task<bool> ExistsPairAsync(int traineeId, int instituteProgramId, int? excludeEnrollmentId = null, CancellationToken cancellationToken = default);
        Task AddAsync(Enrollment enrollment, CancellationToken cancellationToken = default);
        void Remove(Enrollment enrollment);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
