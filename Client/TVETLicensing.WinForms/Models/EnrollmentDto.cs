namespace TVETLicensing.WinForms.Models;

public sealed class EnrollmentDto
{
    public int EnrollmentId { get; set; }
    public int TraineeId { get; set; }
    public string TraineeName { get; set; } = string.Empty;
    public int InstituteProgramId { get; set; }
    public int InstituteId { get; set; }
    public string InstituteName { get; set; } = string.Empty;
    public int ProgramId { get; set; }
    public string ProgramName { get; set; } = string.Empty;
    public DateOnly EnrollmentDate { get; set; }
    public DateOnly? CompletionDate { get; set; }
    public int AttendedHours { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateOnly? WithdrawnDate { get; set; }
    public string? WithdrawalReason { get; set; }
}
