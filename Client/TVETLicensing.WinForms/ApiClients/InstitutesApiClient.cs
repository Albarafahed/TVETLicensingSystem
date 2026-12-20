namespace TVETLicensing.WinForms.ApiClients;

public sealed class InstitutesApiClient(ApiSession session) : ResourceApiClient<InstituteDto>(session, "Institutes")
{
    public Task<List<InstituteDto>> GetAllAsync() => ListAsync();
    public Task<InstituteDto> SaveAsync(int id, SaveInstituteRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
