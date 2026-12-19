using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveInstituteRequest
    {
        [Required, MaxLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ManagerName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }

        public DateOnly LicenseIssueDate { get; set; }
        public DateOnly LicenseExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
