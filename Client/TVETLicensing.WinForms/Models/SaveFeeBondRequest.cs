namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/FeeBonds.</summary>
public sealed class SaveFeeBondRequest
{
    public string BondNumber { get; set; } = string.Empty;
    public int InstituteProgramId { get; set; }
    public DateOnly BondDate { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}
