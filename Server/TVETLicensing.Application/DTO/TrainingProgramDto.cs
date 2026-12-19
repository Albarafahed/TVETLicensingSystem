namespace TVETLicensing.Application.DTO
{
    public sealed class TrainingProgramDto
    {
        public int ProgramId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string ProgramType { get; init; } = string.Empty;
        public decimal DurationHours { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public bool IsActive { get; init; }
    }
}
