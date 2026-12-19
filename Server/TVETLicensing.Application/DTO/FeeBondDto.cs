namespace TVETLicensing.Application.DTO
{
    public sealed class FeeBondDto
    {
        public int FeeBondId { get; init; }
        public string BondNumber { get; init; } = string.Empty;
        public int InstituteProgramId { get; init; }
        public string InstituteName { get; init; } = string.Empty;
        public string ProgramName { get; init; } = string.Empty;
        public DateOnly BondDate { get; init; }
        public decimal Amount { get; init; }
        public string? Description { get; init; }
    }
}
