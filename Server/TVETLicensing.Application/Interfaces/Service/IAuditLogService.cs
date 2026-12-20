using TVETLicensing.Application.DTO;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface IAuditLogService
    {
        Task LogAsync(int? userId, string action, string entityName, string? entityId, string outcome, string? details = null, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<AuditLogDto>> GetLatestAsync(int count = 100, CancellationToken cancellationToken = default);
    }
}
