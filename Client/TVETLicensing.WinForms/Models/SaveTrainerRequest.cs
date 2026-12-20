namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/Trainers.</summary>
public sealed class SaveTrainerRequest
{
    public int InstituteId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public DateOnly? GraduationDate { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
}
