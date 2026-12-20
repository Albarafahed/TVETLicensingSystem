using System.Net;
using System.Net.Http.Json;

namespace TVETLicensing.WinForms.ApiClients;

public sealed class TraineesApiClient(ApiSession session) : ResourceApiClient<TraineeDto>(session, "Trainees")
{
    public Task<List<TraineeDto>> GetAllAsync() => ListAsync();

    public async Task<TraineeDto?> GetByNationalNoAsync(string nationalNo)
    {
        using var res = await Session.SendWithRefreshAsync(() =>
            Session.Http.GetAsync($"api/Trainees/ByNationalNo/{Uri.EscapeDataString(nationalNo)}"));
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return await res.Content.ReadFromJsonAsync<TraineeDto>();
    }

    public Task<TraineeDto> SaveAsync(int id, SaveTraineeRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
