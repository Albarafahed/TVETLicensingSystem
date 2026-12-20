namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/Users.</summary>
public sealed class SaveUserRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string? CurrentPassword { get; set; }
    public string Role { get; set; } = "Staff";
    public bool IsActive { get; set; } = true;
}
