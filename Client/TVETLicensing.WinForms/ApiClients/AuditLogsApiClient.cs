using System.Net.Http.Json;

namespace TVETLicensing.WinForms.ApiClients;

/// <summary>Admin only: the most recent audit entries.</summary>
public sealed class AuditLogsApiClient(ApiSession session)
{
    public async Task<List<AuditLogDto>> GetLatestAsync(int count = 100)
    {
        using var res = await session.SendWithRefreshAsync(() => session.Http.GetAsync($"api/AuditLogs/Latest?count={count}"));
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return await res.Content.ReadFromJsonAsync<List<AuditLogDto>>() ?? [];
    }
}
