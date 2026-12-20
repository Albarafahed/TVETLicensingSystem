namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/InstitutePrograms.</summary>
public sealed class SaveInstituteProgramRequest
{
    public int InstituteId { get; set; }
    public int ProgramId { get; set; }
    public DateOnly LicenseDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
}
