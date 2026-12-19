using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface IInstituteProgramRepository
    {
        Task<IReadOnlyList<InstituteProgram>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default);
        Task<InstituteProgram?> GetByIdAsync(int instituteProgramId, CancellationToken cancellationToken = default);
        Task<bool> ExistsPairAsync(int instituteId, int programId, CancellationToken cancellationToken = default);
        Task AddAsync(InstituteProgram entity, CancellationToken cancellationToken = default);
        void Remove(InstituteProgram entity);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
