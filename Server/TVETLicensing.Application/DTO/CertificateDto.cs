namespace TVETLicensing.Application.DTO
{
    public sealed class CertificateDto
    {
        public int CertificateId { get; init; }
        public string CertificateNumber { get; init; } = string.Empty;
        public int EnrollmentId { get; init; }
        public int TraineeId { get; init; }
        public string TraineeName { get; init; } = string.Empty;
        public string InstituteName { get; init; } = string.Empty;
        public string ProgramName { get; init; } = string.Empty;
        public decimal? Score { get; init; }
        public string GradeValuation { get; init; } = string.Empty;
        public string ResultStatus { get; init; } = string.Empty;
        public DateOnly IssueDate { get; init; }
        public DateOnly? AccreditationDate { get; init; }
        public bool IsAccredited { get; init; }
    }
}
