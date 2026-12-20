namespace TVETLicensing.WinForms.ApiClients;

public sealed class TrainersApiClient(ApiSession session) : ResourceApiClient<TrainerDto>(session, "Trainers")
{
    public Task<List<TrainerDto>> GetAllAsync(int? instituteId = null) => ListAsync(("instituteId", instituteId));
    public Task<TrainerDto> SaveAsync(int id, SaveTrainerRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
