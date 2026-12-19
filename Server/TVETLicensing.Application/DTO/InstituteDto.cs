using System;
using System.Collections.Generic;
using System.Text;

namespace TVETLicensing.Application.DTO
{
    public sealed class InstituteDto
    {
        public int InstituteId { get; init; }
        public string LicenseNumber { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string ManagerName { get; init; } = string.Empty;
        public string? Address { get; init; }
        public string? Phone { get; init; }
        public DateOnly LicenseIssueDate { get; init; }
        public DateOnly LicenseExpiryDate { get; init; }
        public bool IsActive { get; init; }
        public string? Notes { get; init; }
    }

}
