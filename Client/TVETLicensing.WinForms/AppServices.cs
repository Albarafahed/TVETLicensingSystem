using TVETLicensing.WinForms.ApiClients;

namespace TVETLicensing.WinForms;

/// <summary>Single access point to the API clients used by every screen.</summary>
public static class AppServices
{
    public static ApiSession Session { get; } = new();
    public static AuthApiClient Auth { get; } = new(Session);
    public static UsersApiClient Users { get; } = new(Session);
    public static InstitutesApiClient Institutes { get; } = new(Session);
    public static TraineesApiClient Trainees { get; } = new(Session);
    public static TrainersApiClient Trainers { get; } = new(Session);
    public static ProgramsApiClient Programs { get; } = new(Session);
    public static InstituteProgramsApiClient InstitutePrograms { get; } = new(Session);
    public static EnrollmentsApiClient Enrollments { get; } = new(Session);
    public static CertificatesApiClient Certificates { get; } = new(Session);
    public static FeeBondsApiClient FeeBonds { get; } = new(Session);
    public static AuditLogsApiClient AuditLogs { get; } = new(Session);
}
