namespace TVETLicensing.WinForms.ApiClients;

public sealed class FeeBondsApiClient(ApiSession session) : ResourceApiClient<FeeBondDto>(session, "FeeBonds")
{
    public Task<List<FeeBondDto>> GetAllAsync(int? instituteId = null) => ListAsync(("instituteId", instituteId));
    public Task<FeeBondDto> SaveAsync(int id, SaveFeeBondRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
