using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveTrainerRequest
    {
        [Range(1, int.MaxValue)]
        public int InstituteId { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Qualification { get; set; } = string.Empty;

        public DateOnly? GraduationDate { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
