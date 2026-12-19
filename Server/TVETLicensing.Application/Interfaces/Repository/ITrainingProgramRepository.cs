using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface ITrainingProgramRepository
    {
        Task<IReadOnlyList<TrainingProgram>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TrainingProgram?> GetByIdAsync(int programId, CancellationToken cancellationToken = default);
        Task AddAsync(TrainingProgram program, CancellationToken cancellationToken = default);
        void Remove(TrainingProgram program);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
