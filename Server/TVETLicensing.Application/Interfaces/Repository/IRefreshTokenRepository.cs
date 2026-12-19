using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
        Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
        Task RevokeActiveTokensForUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<bool> TryRevokeAsync(int refreshTokenId, string replacedByTokenHash, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
