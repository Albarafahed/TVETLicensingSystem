using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface ITrainingProgramService
    {
        Task<IReadOnlyList<TrainingProgramDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TrainingProgramDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<TrainingProgramDto> CreateAsync(SaveProgramRequest request, CancellationToken cancellationToken = default);
        Task<TrainingProgramDto?> UpdateAsync(int id, SaveProgramRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
