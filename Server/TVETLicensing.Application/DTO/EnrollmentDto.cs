namespace TVETLicensing.Application.DTO
{
    public sealed class EnrollmentDto
    {
        public int EnrollmentId { get; init; }
        public int TraineeId { get; init; }
        public string TraineeName { get; init; } = string.Empty;
        public int InstituteProgramId { get; init; }
        public int InstituteId { get; init; }
        public string InstituteName { get; init; } = string.Empty;
        public int ProgramId { get; init; }
        public string ProgramName { get; init; } = string.Empty;
        public DateOnly EnrollmentDate { get; init; }
        public DateOnly? CompletionDate { get; init; }
        public int AttendedHours { get; init; }
        public string Status { get; init; } = string.Empty;
        public DateOnly? WithdrawnDate { get; init; }
        public string? WithdrawalReason { get; init; }
    }
}
