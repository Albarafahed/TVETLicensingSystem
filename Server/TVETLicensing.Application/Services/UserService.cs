using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services;

public sealed class UserService(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordHasher passwordHasher,
    IAuditLogService auditLogService, IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService) : IUserService
{
    private const string AdminRole = "Admin";

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users.Select(Map).ToList();
    }

    public async Task<UserDto?> GetByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var u = await userRepository.GetByIdAsync(userId, cancellationToken);
        return u is null ? null : Map(u);
    }

    public Task<ServiceResult<UserDto>> CreateAsync(SaveUserRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            return Task.FromResult(ServiceResult<UserDto>.Fail("Password must be at least 8 characters.", 400));

        var passwordHash = passwordHasher.HashPassword(request.Password);

        return unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            if (await userRepository.UsernameOrEmailExistsAsync(request.Username.Trim(), request.Email.Trim(), null, ct))
                return ServiceResult<UserDto>.Fail("Username or email already exists.", 409);

            var user = new User(request.FullName, request.Username, request.Email, passwordHash, request.Role);

            if (!request.IsActive) user.Deactivate();

            await userRepository.AddAsync(user, ct);
            await userRepository.SaveChangesAsync(ct);
            await auditLogService.LogAsync(currentUserService.UserId, "Create", "User", user.UserId.ToString(), "Success", $"Role: {user.Role}", ct);

            return ServiceResult<UserDto>.Ok(Map(user), 201);
        }, cancellationToken);
    }

    public Task<ServiceResult<UserDto>> UpdateAsync(int userId, SaveUserRequest request, int currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var isAdmin = string.Equals(currentUserRole, AdminRole, StringComparison.OrdinalIgnoreCase);
        var isSelf = userId == currentUserId;

        if (!isAdmin && !isSelf)
            return Task.FromResult(ServiceResult<UserDto>.Fail("You can only update your own account.", 403));

        if (!string.IsNullOrWhiteSpace(request.Password) && request.Password.Length < 8)
            return Task.FromResult(ServiceResult<UserDto>.Fail("Password must be at least 8 characters.", 400));

        var passwordHash = string.IsNullOrWhiteSpace(request.Password) ? null : passwordHasher.HashPassword(request.Password);

        return unitOfWork.ExecuteSerializableAsync(async ct =>
        {
            var user = await userRepository.GetByIdAsync(userId, ct);
            if (user is null)
                return ServiceResult<UserDto>.Fail("User not found.", 404);

            if (await userRepository.UsernameOrEmailExistsAsync(request.Username.Trim(), request.Email.Trim(), userId, ct))
                return ServiceResult<UserDto>.Fail("Username or email already exists.", 409);

            var changingPassword = passwordHash is not null;

            if (changingPassword && isSelf)
            {
                if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                    return ServiceResult<UserDto>.Fail("Current password is required to change your password.", 400);

                if (!passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
                    return ServiceResult<UserDto>.Fail("Current password is incorrect.", 400);
            }

            var newRole = request.Role?.Trim() ?? string.Empty;
            var wasActive = user.IsActive;

            var losingAdmin = user.Role == AdminRole && wasActive && isAdmin
                && (!string.Equals(newRole, AdminRole, StringComparison.Ordinal) || !request.IsActive);

            if (losingAdmin)
                await EnsureAnotherActiveAdminAsync(userId, ct);

            user.SetProfile(request.FullName, request.Username, request.Email);

            if (changingPassword)
                user.SetPasswordHash(passwordHash!);

            var roleChanged = isAdmin && !string.Equals(user.Role, newRole, StringComparison.Ordinal);

            if (isAdmin)
            {
                user.ChangeRole(newRole);
                if (request.IsActive) user.Activate();
                else user.Deactivate();
            }

            if (changingPassword || !user.IsActive || roleChanged)
                await refreshTokenRepository.RevokeActiveTokensForUserAsync(userId, ct);

            await userRepository.SaveChangesAsync(ct);
            await auditLogService.LogAsync(currentUserId, "Update", "User", userId.ToString(), "Success", changingPassword ? "Profile updated; password changed" : "Profile updated", ct);

            return ServiceResult<UserDto>.Ok(Map(user));
        }, cancellationToken);
    }

    public Task<UserDto?> UpdateRoleAsync(int userId, UpdateUserRoleRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return unitOfWork.ExecuteSerializableAsync(async ct =>
        {
            var user = await userRepository.GetByIdAsync(userId, ct);
            if (user is null) return null;

            var newRole = request.Role?.Trim() ?? string.Empty;

            if (user.Role == AdminRole && user.IsActive && !string.Equals(newRole, AdminRole, StringComparison.Ordinal))
                await EnsureAnotherActiveAdminAsync(userId, ct);

            var roleChanged = !string.Equals(user.Role, newRole, StringComparison.Ordinal);

            if (roleChanged)
            {
                user.ChangeRole(newRole);
                await refreshTokenRepository.RevokeActiveTokensForUserAsync(userId, ct);
            }

            await userRepository.SaveChangesAsync(ct);
            await auditLogService.LogAsync(currentUserService.UserId, "ChangeRole", "User", userId.ToString(), "Success", $"Role: {user.Role}", ct);

            return Map(user);
        }, cancellationToken);
    }

    public Task<bool> ToggleActiveAsync(int userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.ExecuteSerializableAsync(async ct =>
        {
            var user = await userRepository.GetByIdAsync(userId, ct);
            if (user is null) return false;

            if (user.IsActive)
            {
                if (user.Role == AdminRole)
                    await EnsureAnotherActiveAdminAsync(userId, ct);

                user.Deactivate();
                await refreshTokenRepository.RevokeActiveTokensForUserAsync(userId, ct);
            }
            else
            {
                user.Activate();
            }

            await userRepository.SaveChangesAsync(ct);
            await auditLogService.LogAsync(currentUserService.UserId, "ToggleActive", "User", userId.ToString(), "Success", user.IsActive ? "Activated" : "Deactivated", ct);

            return true;
        }, cancellationToken);
    }

    private async Task EnsureAnotherActiveAdminAsync(int userId, CancellationToken cancellationToken)
    {
        if (await userRepository.CountActiveAdminsAsync(userId, cancellationToken) == 0)
            throw new ConflictException("At least one active administrator must remain.");
    }

    private static UserDto Map(User u) => new()
    {
        UserId = u.UserId,
        FullName = u.FullName,
        Username = u.Username,
        Email = u.Email,
        Role = u.Role,
        IsActive = u.IsActive
    };
}
