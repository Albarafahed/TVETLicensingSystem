using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface IFeeBondService
    {
        Task<IReadOnlyList<FeeBondDto>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default);
        Task<FeeBondDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<FeeBondDto> CreateAsync(SaveFeeBondRequest request, CancellationToken cancellationToken = default);
        Task<FeeBondDto?> UpdateAsync(int id, SaveFeeBondRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
