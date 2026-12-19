using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Application.Requests
{
    public sealed class SaveUserRequest
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MinLength(8)]
        public string? Password { get; set; }

        /// <summary>Required when a user changes their own password.</summary>
        public string? CurrentPassword { get; set; }

        [Required]
        public string Role { get; set; } = "Staff";

        public bool IsActive { get; set; } = true;
    }
}
