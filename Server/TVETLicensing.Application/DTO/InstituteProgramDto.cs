namespace TVETLicensing.Application.DTO
{
    public sealed class InstituteProgramDto
    {
        public int InstituteProgramId { get; init; }
        public int InstituteId { get; init; }
        public string InstituteName { get; init; } = string.Empty;
        public int ProgramId { get; init; }
        public string ProgramName { get; init; } = string.Empty;
        public string ProgramType { get; init; } = string.Empty;
        public DateOnly LicenseDate { get; init; }
        public DateOnly? ExpiryDate { get; init; }
        public bool IsActive { get; init; }
    }
}
