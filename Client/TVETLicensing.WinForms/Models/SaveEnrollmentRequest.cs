namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/Enrollments.</summary>
public sealed class SaveEnrollmentRequest
{
    public int TraineeId { get; set; }
    public int InstituteProgramId { get; set; }
    public DateOnly EnrollmentDate { get; set; }
    public DateOnly? CompletionDate { get; set; }
    public int AttendedHours { get; set; }
    public string Status { get; set; } = "Active";
    public DateOnly? WithdrawnDate { get; set; }
    public string? WithdrawalReason { get; set; }
}
