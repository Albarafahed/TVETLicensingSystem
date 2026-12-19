using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface ICertificateService
    {
        Task<IReadOnlyList<CertificateDto>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default);
        Task<CertificateDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<CertificateDto?> GetByNumberAsync(string certificateNumber, CancellationToken cancellationToken = default);
        Task<CertificateDto> CreateAsync(SaveCertificateRequest request, CancellationToken cancellationToken = default);
        Task<CertificateDto?> UpdateAsync(int id, SaveCertificateRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
