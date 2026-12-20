namespace TVETLicensing.WinForms.Models;

public sealed class CertificateDto
{
    public int CertificateId { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public int EnrollmentId { get; set; }
    public int TraineeId { get; set; }
    public string TraineeName { get; set; } = string.Empty;
    public string InstituteName { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public decimal? Score { get; set; }
    public string GradeValuation { get; set; } = string.Empty;
    public string ResultStatus { get; set; } = string.Empty;
    public DateOnly IssueDate { get; set; }
    public DateOnly? AccreditationDate { get; set; }
    public bool IsAccredited { get; set; }
}
