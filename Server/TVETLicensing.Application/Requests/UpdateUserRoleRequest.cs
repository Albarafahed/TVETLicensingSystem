using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class UpdateUserRoleRequest
    {
        [Required]
        public string Role { get; set; } = "Staff";
    }
}
