namespace TVETLicensing.WinForms.Models;

public sealed class FeeBondDto
{
    public int FeeBondId { get; set; }
    public string BondNumber { get; set; } = string.Empty;
    public int InstituteProgramId { get; set; }
    public string InstituteName { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public DateOnly BondDate { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}
