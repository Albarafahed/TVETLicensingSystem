using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface IFeeBondRepository
    {
        Task<IReadOnlyList<FeeBond>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default);
        Task<FeeBond?> GetByIdAsync(int feeBondId, CancellationToken cancellationToken = default);
        Task<bool> BondNumberExistsAsync(string bondNumber, int? excludeFeeBondId = null, CancellationToken cancellationToken = default);
        Task AddAsync(FeeBond bond, CancellationToken cancellationToken = default);
        void Remove(FeeBond bond);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
