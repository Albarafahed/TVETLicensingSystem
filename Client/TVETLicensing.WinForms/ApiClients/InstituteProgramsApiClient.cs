namespace TVETLicensing.WinForms.ApiClients;

/// <summary>Programs licensed to an institute (route api/InstitutePrograms).</summary>
public sealed class InstituteProgramsApiClient(ApiSession session)
    : ResourceApiClient<InstituteProgramDto>(session, "InstitutePrograms")
{
    public Task<List<InstituteProgramDto>> GetAllAsync(int? instituteId = null) => ListAsync(("instituteId", instituteId));
    public Task<InstituteProgramDto> SaveAsync(int id, SaveInstituteProgramRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
