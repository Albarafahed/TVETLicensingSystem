namespace TVETLicensing.WinForms.Models;

public sealed class InstituteDto
{
    public int InstituteId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ManagerName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public DateOnly LicenseIssueDate { get; set; }
    public DateOnly LicenseExpiryDate { get; set; }
    public bool IsActive { get; set; }
    public string? Notes { get; set; }
}
