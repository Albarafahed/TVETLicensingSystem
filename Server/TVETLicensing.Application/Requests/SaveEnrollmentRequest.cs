using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveEnrollmentRequest
    {
        [Range(1, int.MaxValue)]
        public int TraineeId { get; set; }

        [Range(1, int.MaxValue)]
        public int InstituteProgramId { get; set; }

        public DateOnly EnrollmentDate { get; set; }
        public DateOnly? CompletionDate { get; set; }
        public int AttendedHours { get; set; }

        [Required]
        public string Status { get; set; } = "Active";

        /// <summary>Required when Status is Withdrawn.</summary>
        public DateOnly? WithdrawnDate { get; set; }

        [MaxLength(250)]
        public string? WithdrawalReason { get; set; }
    }
}
