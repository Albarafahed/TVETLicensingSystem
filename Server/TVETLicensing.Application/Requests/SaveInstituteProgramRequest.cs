using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveInstituteProgramRequest
    {
        [Range(1, int.MaxValue)]
        public int InstituteId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProgramId { get; set; }

        public DateOnly LicenseDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
