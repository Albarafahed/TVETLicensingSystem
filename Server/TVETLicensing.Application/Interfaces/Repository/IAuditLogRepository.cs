using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<AuditLog>> GetLatestAsync(int count = 100, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
