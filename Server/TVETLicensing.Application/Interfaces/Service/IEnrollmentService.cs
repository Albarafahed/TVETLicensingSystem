using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface IEnrollmentService
    {
        Task<IReadOnlyList<EnrollmentDto>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default);
        Task<EnrollmentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<EnrollmentDto> CreateAsync(SaveEnrollmentRequest request, CancellationToken cancellationToken = default);
        Task<EnrollmentDto?> UpdateAsync(int id, SaveEnrollmentRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
