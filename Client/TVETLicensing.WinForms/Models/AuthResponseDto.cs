namespace TVETLicensing.WinForms.Models;

/// <summary>Mirrors the API AuthResponseDto.</summary>
public sealed class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAtUtc { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiresAtUtc { get; set; }
    public UserDto User { get; set; } = new();
}
