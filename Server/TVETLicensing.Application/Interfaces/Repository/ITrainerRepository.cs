using System;
using System.Collections.Generic;
using System.Text;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Interfaces.Repository
{
    public interface ITrainerRepository
    {
        Task<IReadOnlyList<Trainer>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default);
        Task<Trainer?> GetByIdAsync(int trainerId, CancellationToken cancellationToken = default);
        Task AddAsync(Trainer trainer, CancellationToken cancellationToken = default);
        void Remove(Trainer trainer);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
