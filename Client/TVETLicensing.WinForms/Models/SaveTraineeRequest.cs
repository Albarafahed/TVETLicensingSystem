namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/Trainees.</summary>
public sealed class SaveTraineeRequest
{
    public string? NationalNo { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
}
