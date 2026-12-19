namespace TVETLicensing.Application.DTO
{
    public sealed class TrainerDto
    {
        public int TrainerId { get; init; }
        public int InstituteId { get; init; }
        public string InstituteName { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public string Qualification { get; init; } = string.Empty;
        public DateOnly? GraduationDate { get; init; }
        public string? Phone { get; init; }
        public bool IsActive { get; init; }
    }
}
