using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        string HashRefreshToken(string refreshToken);
        DateTime GetAccessTokenExpiration();
        DateTime GetRefreshTokenExpiration();
    }
}
