using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Domain.Entities;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class UserRepository(TvetDbContext db) : IUserRepository
    {
        public Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default)
            => db.Users.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
            => db.Users.FirstOrDefaultAsync(x => x.Username == username, cancellationToken);

        public Task<bool> UsernameOrEmailExistsAsync(string username, string email, int? excludeUserId = null, CancellationToken cancellationToken = default)
            => db.Users.AnyAsync(x => (x.Username == username || x.Email == email)
                                      && (!excludeUserId.HasValue || x.UserId != excludeUserId.Value), cancellationToken);

        public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
            => db.Users.AnyAsync(cancellationToken);

        public Task<int> CountActiveAdminsAsync(int? excludeUserId = null, CancellationToken cancellationToken = default)
            => db.Users.CountAsync(x => x.Role == "Admin" && x.IsActive
                                        && (!excludeUserId.HasValue || x.UserId != excludeUserId.Value), cancellationToken);

        public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
            => await db.Users.AsNoTracking().OrderBy(x => x.UserId).ToListAsync(cancellationToken);

        public Task AddAsync(User user, CancellationToken cancellationToken = default)
            => db.Users.AddAsync(user, cancellationToken).AsTask();

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);
        public Task<User?> GetByUsernameForAuthenticationAsync(string username, CancellationToken cancellationToken = default)
    => db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Username == username, cancellationToken);
        public async Task<bool> RegisterFailedLoginAsync(int userId, DateTime nowUtc, CancellationToken cancellationToken = default)
        {
            var affected = await db.Users
                .Where(x => x.UserId == userId && x.IsActive && (!x.LockoutEndUtc.HasValue || x.LockoutEndUtc <= nowUtc))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.LockoutEndUtc, x => x.FailedLoginCount + 1 >= User.MaxFailedLoginAttempts ? nowUtc.Add(User.LockoutDuration) : x.LockoutEndUtc)
                    .SetProperty(x => x.FailedLoginCount, x => x.FailedLoginCount + 1 >= User.MaxFailedLoginAttempts ? 0 : x.FailedLoginCount + 1), cancellationToken);

            return affected == 1;
        }
    }
}
