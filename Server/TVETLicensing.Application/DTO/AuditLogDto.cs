namespace TVETLicensing.Application.DTO
{
    public sealed class AuditLogDto
    {
        public long AuditLogId { get; init; }
        public int? UserId { get; init; }
        public string Action { get; init; } = string.Empty;
        public string EntityName { get; init; } = string.Empty;
        public string? EntityId { get; init; }
        public string Outcome { get; init; } = string.Empty;
        public string? Details { get; init; }
        public DateTime CreatedAtUtc { get; init; }
    }
}
