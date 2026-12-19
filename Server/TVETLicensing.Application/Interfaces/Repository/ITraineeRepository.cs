using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface ITraineeRepository
    {
        Task<IReadOnlyList<Trainee>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Trainee?> GetByIdAsync(int traineeId, CancellationToken cancellationToken = default);
        Task<Trainee?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default);
        Task AddAsync(Trainee trainee, CancellationToken cancellationToken = default);
        void Remove(Trainee trainee);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
