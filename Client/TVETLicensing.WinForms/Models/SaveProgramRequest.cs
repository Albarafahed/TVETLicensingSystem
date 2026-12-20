namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/Programs.</summary>
public sealed class SaveProgramRequest
{
    public string Name { get; set; } = string.Empty;
    public string ProgramType { get; set; } = string.Empty;
    public decimal DurationHours { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
}
