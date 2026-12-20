using System.Net;
using System.Net.Http.Json;

namespace TVETLicensing.WinForms.ApiClients;

public sealed class CertificatesApiClient(ApiSession session) : ResourceApiClient<CertificateDto>(session, "Certificates")
{
    public Task<List<CertificateDto>> GetAllAsync(int? instituteId = null, int? traineeId = null)
        => ListAsync(("instituteId", instituteId), ("traineeId", traineeId));

    public async Task<CertificateDto?> GetByNumberAsync(string certificateNumber)
    {
        using var res = await Session.SendWithRefreshAsync(() =>
            Session.Http.GetAsync($"api/Certificates/ByNumber/{Uri.EscapeDataString(certificateNumber)}"));
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return await res.Content.ReadFromJsonAsync<CertificateDto>();
    }

    public Task<CertificateDto> SaveAsync(int id, SaveCertificateRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
