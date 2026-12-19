using System;
using System.Collections.Generic;
using System.Text;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface IInstituteService
    {
        Task<IReadOnlyList<InstituteDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<InstituteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<InstituteDto> CreateAsync(SaveInstituteRequest request, CancellationToken cancellationToken = default);
        Task<InstituteDto?> UpdateAsync(int id, SaveInstituteRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
