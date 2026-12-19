using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface IInstituteProgramService
    {
        Task<IReadOnlyList<InstituteProgramDto>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default);
        Task<InstituteProgramDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<InstituteProgramDto>> CreateAsync(SaveInstituteProgramRequest request, CancellationToken cancellationToken = default);
        Task<InstituteProgramDto?> UpdateAsync(int id, SaveInstituteProgramRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
