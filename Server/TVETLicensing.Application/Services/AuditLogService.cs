using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services;

public sealed class AuditLogService(IAuditLogRepository repository) : IAuditLogService
{
    public async Task LogAsync(
        int? userId,
        string action,
        string entityName,
        string? entityId,
        string outcome,
        string? details = null,
        CancellationToken cancellationToken = default)
    {
        var log = new AuditLog(userId, action, entityName, entityId, outcome, details);
        await repository.AddAsync(log, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetLatestAsync(int count = 100, CancellationToken cancellationToken = default)
    {
        var logs = await repository.GetLatestAsync(count, cancellationToken);
        return logs.Select(l => new AuditLogDto
        {
            AuditLogId = l.AuditLogId,
            UserId = l.UserId,
            Action = l.Action,
            EntityName = l.EntityName,
            EntityId = l.EntityId,
            Outcome = l.Outcome,
            Details = l.Details,
            CreatedAtUtc = l.CreatedAtUtc
        }).ToList();
    }
}
