using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class AuditLogRepository(TvetDbContext db) : IAuditLogRepository
    {
        public Task AddAsync(AuditLog log, CancellationToken cancellationToken = default)
            => db.AuditLogs.AddAsync(log, cancellationToken).AsTask();

        public async Task<IReadOnlyList<AuditLog>> GetLatestAsync(int count = 100, CancellationToken cancellationToken = default)
            => await db.AuditLogs.AsNoTracking().OrderByDescending(x => x.AuditLogId).Take(count).ToListAsync(cancellationToken);

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
