using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveTraineeRequest
    {
        [MaxLength(50)]
        public string? NationalNo { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }
    }
}
