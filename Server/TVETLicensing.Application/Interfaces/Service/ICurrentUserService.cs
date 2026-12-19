namespace TVETLicensing.Application.Interfaces.Service
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string? Role { get; }
        bool IsAuthenticated { get; }
    }
}
