
using Microsoft.Extensions.Logging;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork,
    IAuditLogService auditLogService,
    ILogger<AuthService> logger) : IAuthService
{
    private static readonly string DummyPasswordHash = new PasswordHasher().HashPassword("timing-equalization-only");

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Password != request.ConfirmPassword)
            throw new ArgumentException("Password and confirmation password do not match.");

        var username = request.Username.Trim();
        var email = request.Email.Trim();

        try
        {
            var response = await unitOfWork.ExecuteSerializableAsync(async ct =>
            {
                if (await userRepository.AnyAsync(ct))
                    throw new ForbiddenAccessException("Public registration is closed. Ask an administrator to create your account.");

                if (await userRepository.UsernameOrEmailExistsAsync(username, email, null, ct))
                    throw new ConflictException("Username or email already exists.");

                var user = new User(request.FullName, username, email, passwordHasher.HashPassword(request.Password), "Admin");

                await userRepository.AddAsync(user, ct);
                await userRepository.SaveChangesAsync(ct);

                var auth = await CreateAuthResponseAsync(user, ct);
                await auditLogService.LogAsync(user.UserId, "Register", "User", user.UserId.ToString(), "Success", "Bootstrap administrator", ct);

                return auth;
            }, cancellationToken);

            logger.LogInformation("Bootstrap administrator created. UserId: {UserId}", response.User.UserId);
            return response;
        }
        catch (Exception ex) when (ex is ForbiddenAccessException or ConflictException)
        {
            await auditLogService.LogAsync(null, "Register", "User", null, "Failure", ex.Message, cancellationToken);
            throw;
        }
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var username = request.Username.Trim();

        var result = await unitOfWork.ExecuteSerializableAsync(async ct =>
        {
            var user = await userRepository.GetByUsernameAsync(username, ct);

            if (user is null)
            {
                passwordHasher.VerifyPassword(request.Password, DummyPasswordHash);
                await auditLogService.LogAsync(null, "Login", "User", null, "Failure", "Unknown username", ct);
                return (Response: (AuthResponseDto?)null, Failure: "Invalid username or password.");
            }

            var now = DateTime.UtcNow;

            if (user.IsLockedOut(now))
            {
                await auditLogService.LogAsync(user.UserId, "Login", "User", user.UserId.ToString(), "Failure", "Account locked", ct);
                return (Response: (AuthResponseDto?)null, Failure: "Account is temporarily locked. Try again later.");
            }

            if (!user.IsActive)
            {
                await auditLogService.LogAsync(user.UserId, "Login", "User", user.UserId.ToString(), "Failure", "Inactive user", ct);
                return (Response: (AuthResponseDto?)null, Failure: "User account is inactive.");
            }

            if (!passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                await userRepository.RegisterFailedLoginAsync(user.UserId, now, ct);
                await auditLogService.LogAsync(user.UserId, "Login", "User", user.UserId.ToString(), "Failure", "Invalid credentials", ct);
                return (Response: (AuthResponseDto?)null, Failure: "Invalid username or password.");
            }

            user.ResetFailedLogins();

            if (passwordHasher.NeedsRehash(user.PasswordHash))
                user.SetPasswordHash(passwordHasher.HashPassword(request.Password));

            await userRepository.SaveChangesAsync(ct);

            var response = await CreateAuthResponseAsync(user, ct);
            await auditLogService.LogAsync(user.UserId, "Login", "User", user.UserId.ToString(), "Success", null, ct);

            return (Response: (AuthResponseDto?)response, Failure: (string?)null);
        }, cancellationToken);

        if (result.Response is null)
            throw new UnauthorizedAccessException(result.Failure);

        return result.Response;
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var hash = tokenService.HashRefreshToken(request.RefreshToken);

        var result = await unitOfWork.ExecuteSerializableAsync(async ct =>
        {
            var existing = await refreshTokenRepository.GetByTokenHashAsync(hash, ct);

            if (existing is null)
                return (Response: (AuthResponseDto?)null, ReuseUserId: (int?)null);

            if (existing.RevokedAtUtc is not null)
            {
                if (existing.ReplacedByTokenHash is null)
                    return (Response: (AuthResponseDto?)null, ReuseUserId: (int?)null);

                await RevokeSessionsForReuseAsync(existing.UserId, ct);
                return (Response: (AuthResponseDto?)null, ReuseUserId: (int?)existing.UserId);
            }

            if (!existing.IsActive || !existing.User.IsActive)
                return (Response: (AuthResponseDto?)null, ReuseUserId: (int?)null);

            var newRefreshToken = tokenService.GenerateRefreshToken();
            var newHash = tokenService.HashRefreshToken(newRefreshToken);
            var newExpiry = tokenService.GetRefreshTokenExpiration();

            var rotated = await refreshTokenRepository.TryRevokeAsync(existing.RefreshTokenId, newHash, ct);

            if (!rotated)
            {
                var latest = await refreshTokenRepository.GetByTokenHashAsync(hash, ct);

                if (latest?.RevokedAtUtc is not null && latest.ReplacedByTokenHash is not null)
                {
                    await RevokeSessionsForReuseAsync(latest.UserId, ct);
                    return (Response: (AuthResponseDto?)null, ReuseUserId: (int?)latest.UserId);
                }

                return (Response: (AuthResponseDto?)null, ReuseUserId: (int?)null);
            }

            await refreshTokenRepository.AddAsync(new RefreshToken(existing.UserId, newHash, newExpiry), ct);
            await refreshTokenRepository.SaveChangesAsync(ct);

            var response = new AuthResponseDto
            {
                AccessToken = tokenService.GenerateAccessToken(existing.User),
                AccessTokenExpiresAtUtc = tokenService.GetAccessTokenExpiration(),
                RefreshToken = newRefreshToken,
                RefreshTokenExpiresAtUtc = newExpiry,
                User = MapUser(existing.User)
            };

            await auditLogService.LogAsync(existing.UserId, "Refresh", "User", existing.UserId.ToString(), "Success", null, ct);

            return (Response: (AuthResponseDto?)response, ReuseUserId: (int?)null);
        }, cancellationToken);

        if (result.ReuseUserId.HasValue)
        {
            logger.LogWarning("Refresh token reuse detected for UserId {UserId}. All sessions revoked.", result.ReuseUserId.Value);
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        return result.Response ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");
    }

    public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var hash = tokenService.HashRefreshToken(request.RefreshToken);

        await unitOfWork.ExecuteSerializableAsync(async ct =>
        {
            var existing = await refreshTokenRepository.GetByTokenHashAsync(hash, ct);

            if (existing is null)
            {
                await auditLogService.LogAsync(null, "Logout", "User", null, "Failure", "Unknown refresh token", ct);
                return true;
            }

            if (!existing.IsActive)
                return true;

            var revoked = await refreshTokenRepository.TryRevokeAsync(existing.RefreshTokenId, null, ct);

            if (!revoked)
                return true;

            await auditLogService.LogAsync(existing.UserId, "Logout", "User", existing.UserId.ToString(), "Success", null, ct);
            return true;
        }, cancellationToken);
    }

    private async Task RevokeSessionsForReuseAsync(int userId, CancellationToken cancellationToken)
    {
        await refreshTokenRepository.RevokeActiveTokensForUserAsync(userId, cancellationToken);

        await auditLogService.LogAsync(userId, "Refresh", "User", userId.ToString(), "Failure", "Refresh token reuse detected; all sessions revoked", cancellationToken);
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(User user, CancellationToken ct)
    {
        var refreshToken = tokenService.GenerateRefreshToken();
        var refreshHash = tokenService.HashRefreshToken(refreshToken);
        var refreshExpiry = tokenService.GetRefreshTokenExpiration();

        await refreshTokenRepository.AddAsync(new RefreshToken(user.UserId, refreshHash, refreshExpiry), ct);
        await refreshTokenRepository.SaveChangesAsync(ct);

        return new AuthResponseDto
        {
            AccessToken = tokenService.GenerateAccessToken(user),
            AccessTokenExpiresAtUtc = tokenService.GetAccessTokenExpiration(),
            RefreshToken = refreshToken,
            RefreshTokenExpiresAtUtc = refreshExpiry,
            User = MapUser(user)
        };
    }

    private static UserDto MapUser(User u) => new()
    {
        UserId = u.UserId,
        FullName = u.FullName,
        Username = u.Username,
        Email = u.Email,
        Role = u.Role,
        IsActive = u.IsActive
    };
}
