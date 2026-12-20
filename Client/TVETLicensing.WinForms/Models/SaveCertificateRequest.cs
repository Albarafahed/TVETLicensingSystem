namespace TVETLicensing.WinForms.Models;

/// <summary>Payload for POST/PUT api/Certificates.</summary>
public sealed class SaveCertificateRequest
{
    public string CertificateNumber { get; set; } = string.Empty;
    public int EnrollmentId { get; set; }
    public decimal? Score { get; set; }
    public string GradeValuation { get; set; } = string.Empty;
    public string ResultStatus { get; set; } = "Passed";
    public DateOnly IssueDate { get; set; }
    public DateOnly? AccreditationDate { get; set; }
    public bool IsAccredited { get; set; }
}
