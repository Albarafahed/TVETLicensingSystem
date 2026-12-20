namespace TVETLicensing.WinForms.Models;

public sealed class TraineeDto
{
    public int TraineeId { get; set; }
    public string? NationalNo { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
}
