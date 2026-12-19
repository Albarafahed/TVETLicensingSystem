namespace TVETLicensing.Application.DTO
{
    public sealed class TraineeDto
    {
        public int TraineeId { get; init; }
        public string? NationalNo { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string? Address { get; init; }
        public string? Phone { get; init; }
    }
}
