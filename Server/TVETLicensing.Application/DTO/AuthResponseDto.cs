using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.DTO
{
    public sealed class AuthResponseDto
    {
        public string AccessToken { get; init; } = string.Empty;
        public DateTime AccessTokenExpiresAtUtc { get; init; }
        public string RefreshToken { get; init; } = string.Empty;
        public DateTime RefreshTokenExpiresAtUtc { get; init; }
        public UserDto User { get; init; } = new();
    }
}
