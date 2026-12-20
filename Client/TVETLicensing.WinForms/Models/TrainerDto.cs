namespace TVETLicensing.WinForms.Models;

public sealed class TrainerDto
{
    public int TrainerId { get; set; }
    public int InstituteId { get; set; }
    public string InstituteName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public DateOnly? GraduationDate { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
}
