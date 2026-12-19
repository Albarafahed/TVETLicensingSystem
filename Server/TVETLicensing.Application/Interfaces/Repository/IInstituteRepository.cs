using System;
using System.Collections.Generic;
using System.Text;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface IInstituteRepository
    {
        Task<IReadOnlyList<Institute>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Institute?> GetByIdAsync(int instituteId, CancellationToken cancellationToken = default);
        Task<bool> LicenseNumberExistsAsync(string licenseNumber, int? excludeId = null, CancellationToken cancellationToken = default);
        Task AddAsync(Institute institute, CancellationToken cancellationToken = default);
        void Remove(Institute institute);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
