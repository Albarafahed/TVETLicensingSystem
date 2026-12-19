namespace TVETLicensing.Domain.Entities;

public sealed class Certificate
{
    public int CertificateId { get; private set; }
    public string CertificateNumber { get; private set; } = string.Empty;
    public int EnrollmentId { get; private set; }
    public decimal? Score { get; private set; }
    public string GradeValuation { get; private set; } = string.Empty;
    public string ResultStatus { get; private set; } = "Passed";
    public DateOnly IssueDate { get; private set; }
    public DateOnly? AccreditationDate { get; private set; }
    public bool IsAccredited { get; private set; }

    public Enrollment Enrollment { get; private set; } = null!;

    private Certificate() { }

    public Certificate(
        string certificateNumber,
        int enrollmentId,
        decimal? score,
        string gradeValuation,
        string resultStatus,
        DateOnly issueDate,
        DateOnly? accreditationDate,
        bool isAccredited)
    {
        Update(certificateNumber, enrollmentId, score, gradeValuation, resultStatus, issueDate, accreditationDate, isAccredited);
    }

    public void Update(
        string certificateNumber,
        int enrollmentId,
        decimal? score,
        string gradeValuation,
        string resultStatus,
        DateOnly issueDate,
        DateOnly? accreditationDate,
        bool isAccredited)
    {
        if (string.IsNullOrWhiteSpace(certificateNumber))
            throw new ArgumentException("Certificate number is required.", nameof(certificateNumber));
        if (enrollmentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(enrollmentId));
        if (string.IsNullOrWhiteSpace(gradeValuation))
            throw new ArgumentException("Grade valuation is required.", nameof(gradeValuation));

        var normalizedResult = resultStatus?.Trim() ?? "Passed";
        if (normalizedResult is not ("Passed" or "Failed"))
            throw new ArgumentException("Result status must be Passed or Failed.", nameof(resultStatus));
        if (score.HasValue && (score.Value < 0 || score.Value > 100))
            throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");
        if (isAccredited && !accreditationDate.HasValue)
            throw new ArgumentException("An accredited certificate requires an accreditation date.", nameof(accreditationDate));
        if (accreditationDate.HasValue && accreditationDate.Value < issueDate)
            throw new ArgumentException("Accreditation date cannot be earlier than issue date.", nameof(accreditationDate));

        CertificateNumber = certificateNumber.Trim();
        EnrollmentId = enrollmentId;
        Score = score;
        GradeValuation = gradeValuation.Trim();
        ResultStatus = normalizedResult;
        IssueDate = issueDate;
        AccreditationDate = accreditationDate;
        IsAccredited = isAccredited;
    }
}
