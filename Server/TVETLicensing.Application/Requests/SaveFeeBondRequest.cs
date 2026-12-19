using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveFeeBondRequest
    {
        [Required, MaxLength(50)]
        public string BondNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int InstituteProgramId { get; set; }

        public DateOnly BondDate { get; set; }

        [Range(0.01, 100000000)]
        public decimal Amount { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }
    }
}
