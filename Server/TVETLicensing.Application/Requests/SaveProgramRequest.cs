using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveProgramRequest
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string ProgramType { get; set; } = string.Empty;

        [Range(0.5, 10000)]
        public decimal DurationHours { get; set; }

        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
