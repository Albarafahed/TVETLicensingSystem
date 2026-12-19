using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface ITraineeService
    {
        Task<IReadOnlyList<TraineeDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TraineeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<TraineeDto?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default);
        Task<TraineeDto> CreateAsync(SaveTraineeRequest request, CancellationToken cancellationToken = default);
        Task<TraineeDto?> UpdateAsync(int id, SaveTraineeRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
