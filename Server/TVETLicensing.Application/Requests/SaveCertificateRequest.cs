using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveCertificateRequest
    {
        [Required, MaxLength(50)]
        public string CertificateNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int EnrollmentId { get; set; }

        public decimal? Score { get; set; }

        [Required, MaxLength(50)]
        public string GradeValuation { get; set; } = string.Empty;

        [Required]
        public string ResultStatus { get; set; } = "Passed";

        public DateOnly IssueDate { get; set; }
        public DateOnly? AccreditationDate { get; set; }
        public bool IsAccredited { get; set; }
    }
}
