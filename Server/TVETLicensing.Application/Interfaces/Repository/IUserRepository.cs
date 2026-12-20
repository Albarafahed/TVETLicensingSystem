using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task<bool> UsernameOrEmailExistsAsync(string username, string email, int? excludeUserId = null, CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(CancellationToken cancellationToken = default);
        Task<int> CountActiveAdminsAsync(int? excludeUserId = null, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(User user, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<User?> GetByUsernameForAuthenticationAsync(string username, CancellationToken cancellationToken = default);
        Task<bool> RegisterFailedLoginAsync(int userId, DateTime nowUtc, CancellationToken cancellationToken = default);
    }
}
