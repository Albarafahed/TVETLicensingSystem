using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface ITrainerService
    {
        Task<IReadOnlyList<TrainerDto>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default);
        Task<TrainerDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<TrainerDto> CreateAsync(SaveTrainerRequest request, CancellationToken cancellationToken = default);
        Task<TrainerDto?> UpdateAsync(int id, SaveTrainerRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
