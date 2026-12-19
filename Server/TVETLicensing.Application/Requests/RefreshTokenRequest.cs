using System.ComponentModel.DataAnnotations;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Requests
{
    public sealed class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
