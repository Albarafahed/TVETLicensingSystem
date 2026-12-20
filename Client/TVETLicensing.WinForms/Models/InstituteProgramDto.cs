namespace TVETLicensing.WinForms.Models;

public sealed class InstituteProgramDto
{
    public int InstituteProgramId { get; set; }
    public int InstituteId { get; set; }
    public string InstituteName { get; set; } = string.Empty;
    public int ProgramId { get; set; }
    public string ProgramName { get; set; } = string.Empty;
    public string ProgramType { get; set; } = string.Empty;
    public DateOnly LicenseDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public bool IsActive { get; set; }
}
