using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class RefreshTokenRepository(TvetDbContext db) : IRefreshTokenRepository
    {
        public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    => db.RefreshTokens.AsNoTracking().Include(x => x.User).FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
            => db.RefreshTokens.AddAsync(refreshToken, cancellationToken).AsTask();

        public Task RevokeActiveTokensForUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            return db.RefreshTokens
                .Where(x => x.UserId == userId && x.RevokedAtUtc == null && x.ExpiresAtUtc > now)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAtUtc, now), cancellationToken);
        }

        public async Task<bool> TryRevokeAsync(int refreshTokenId, string? replacedByTokenHash, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var affected = await db.RefreshTokens
                .Where(x => x.RefreshTokenId == refreshTokenId && x.RevokedAtUtc == null && x.ExpiresAtUtc > now)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.RevokedAtUtc, now)
                    .SetProperty(x => x.ReplacedByTokenHash, replacedByTokenHash), cancellationToken);

            return affected == 1;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);


    }
}