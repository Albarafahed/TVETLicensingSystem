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
    IPasswordHasher passwordHasher) : IUserService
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

    public async Task<ServiceResult<UserDto>> CreateAsync(SaveUserRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            return ServiceResult<UserDto>.Fail("Password must be at least 8 characters.", 400);

        if (await userRepository.UsernameOrEmailExistsAsync(request.Username.Trim(), request.Email.Trim(), null, cancellationToken))
            return ServiceResult<UserDto>.Fail("Username or email already exists.", 409);

        var user = new User(
            request.FullName,
            request.Username,
            request.Email,
            passwordHasher.HashPassword(request.Password),
            request.Role);

        if (!request.IsActive) user.Deactivate();

        await userRepository.AddAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult<UserDto>.Ok(Map(user), 201);
    }

    public async Task<ServiceResult<UserDto>> UpdateAsync(
        int userId,
        SaveUserRequest request,
        int currentUserId,
        string currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var isAdmin = string.Equals(currentUserRole, AdminRole, StringComparison.OrdinalIgnoreCase);
        var isSelf = userId == currentUserId;
        if (!isAdmin && !isSelf)
            return ServiceResult<UserDto>.Fail("You can only update your own account.", 403);

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return ServiceResult<UserDto>.Fail("User not found.", 404);

        if (await userRepository.UsernameOrEmailExistsAsync(request.Username.Trim(), request.Email.Trim(), userId, cancellationToken))
            return ServiceResult<UserDto>.Fail("Username or email already exists.", 409);

        var changingPassword = !string.IsNullOrWhiteSpace(request.Password);
        if (changingPassword)
        {
            if (request.Password!.Length < 8)
                return ServiceResult<UserDto>.Fail("Password must be at least 8 characters.", 400);

            // Changing your own password requires the current one, so a stolen access token alone is not enough.
            if (isSelf)
            {
                if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                    return ServiceResult<UserDto>.Fail("Current password is required to change your password.", 400);
                if (!passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
                    return ServiceResult<UserDto>.Fail("Current password is incorrect.", 400);
            }
        }

        var newRole = request.Role?.Trim() ?? string.Empty;
        var losingAdmin = user.Role == AdminRole && user.IsActive
            && isAdmin && (!string.Equals(newRole, AdminRole, StringComparison.Ordinal) || !request.IsActive);
        if (losingAdmin)
            await EnsureAnotherActiveAdminAsync(userId, cancellationToken);

        user.SetProfile(request.FullName, request.Username, request.Email);

        if (changingPassword)
            user.SetPasswordHash(passwordHasher.HashPassword(request.Password!));

        if (isAdmin)
        {
            user.ChangeRole(newRole);
            if (request.IsActive) user.Activate();
            else user.Deactivate();
        }

        // Ending existing sessions after a password change or a deactivation.
        if (changingPassword || !user.IsActive)
            await refreshTokenRepository.RevokeActiveTokensForUserAsync(userId, cancellationToken);

        await userRepository.SaveChangesAsync(cancellationToken);
      

        return ServiceResult<UserDto>.Ok(Map(user));
    }

    public async Task<UserDto?> UpdateRoleAsync(int userId, UpdateUserRoleRequest request, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null) return null;

        var newRole = request.Role?.Trim() ?? string.Empty;
        if (user.Role == AdminRole && user.IsActive && !string.Equals(newRole, AdminRole, StringComparison.Ordinal))
            await EnsureAnotherActiveAdminAsync(userId, cancellationToken);

        user.ChangeRole(newRole);
        await userRepository.SaveChangesAsync(cancellationToken);
        return Map(user);
    }

    public async Task<bool> ToggleActiveAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null) return false;

        if (user.IsActive)
        {
            if (user.Role == AdminRole)
                await EnsureAnotherActiveAdminAsync(userId, cancellationToken);

            user.Deactivate();
            await refreshTokenRepository.RevokeActiveTokensForUserAsync(userId, cancellationToken);
        }
        else
        {
            user.Activate();
        }

        await userRepository.SaveChangesAsync(cancellationToken);
        
        return true;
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
