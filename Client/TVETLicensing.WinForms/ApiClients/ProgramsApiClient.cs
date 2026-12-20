namespace TVETLicensing.WinForms.ApiClients;

/// <summary>Training programs (route api/Programs).</summary>
public sealed class ProgramsApiClient(ApiSession session) : ResourceApiClient<TrainingProgramDto>(session, "Programs")
{
    public Task<List<TrainingProgramDto>> GetAllAsync() => ListAsync();
    public Task<TrainingProgramDto> SaveAsync(int id, SaveProgramRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
