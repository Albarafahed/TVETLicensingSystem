namespace TVETLicensing.WinForms.ApiClients;

public sealed class EnrollmentsApiClient(ApiSession session) : ResourceApiClient<EnrollmentDto>(session, "Enrollments")
{
    public Task<List<EnrollmentDto>> GetAllAsync(int? instituteId = null, int? traineeId = null)
        => ListAsync(("instituteId", instituteId), ("traineeId", traineeId));

    public Task<EnrollmentDto> SaveAsync(int id, SaveEnrollmentRequest request) => SaveCoreAsync(id, request);
    public Task<bool> DeleteAsync(int id) => DeleteCoreAsync(id);
}
