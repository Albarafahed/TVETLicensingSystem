using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class RefreshTokenRepository(TvetDbContext db) : IRefreshTokenRepository
    {
        public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
            => db.RefreshTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
            => db.RefreshTokens.AddAsync(refreshToken, cancellationToken).AsTask();

        public async Task RevokeActiveTokensForUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var active = await db.RefreshTokens
                .Where(x => x.UserId == userId && x.RevokedAtUtc == null && x.ExpiresAtUtc > now)
                .ToListAsync(cancellationToken);

            foreach (var token in active)
                token.Revoke();
        }

        /// <summary>
        /// Revokes the token only if it is still active, in a single UPDATE statement.
        /// Returns false when another request already rotated it (the caller treats that as reuse).
        /// </summary>
        public async Task<bool> TryRevokeAsync(int refreshTokenId, string replacedByTokenHash, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var affected = await db.RefreshTokens
                .Where(x => x.RefreshTokenId == refreshTokenId && x.RevokedAtUtc == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.RevokedAtUtc, now)
                    .SetProperty(x => x.ReplacedByTokenHash, replacedByTokenHash), cancellationToken);
            return affected == 1;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
    }
}
