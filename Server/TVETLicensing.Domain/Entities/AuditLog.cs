namespace TVETLicensing.Domain.Entities;

public sealed class AuditLog
{
    public long AuditLogId { get; private set; }
    public int? UserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityName { get; private set; } = string.Empty;
    public string? EntityId { get; private set; }
    public string Outcome { get; private set; } = string.Empty;
    public string? Details { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    private AuditLog() { }

    public AuditLog(int? userId, string action, string entityName, string? entityId, string outcome, string? details = null)
    {
        UserId = userId;
        Action = action;
        EntityName = entityName;
        EntityId = entityId;
        Outcome = outcome;
        Details = details;
    }
}
