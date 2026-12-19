using Microsoft.EntityFrameworkCore;
using System.Data;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Infrastructure.Persistence;

namespace TVETLicensing.Infrastructure.Repositories
{
    public sealed class UnitOfWork(TvetDbContext db) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);

        public Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken = default)
            => RunInTransactionAsync(action, IsolationLevel.ReadCommitted, cancellationToken);

        public Task<T> ExecuteSerializableAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken = default)
            => RunInTransactionAsync(action, IsolationLevel.Serializable, cancellationToken);

        private async Task<T> RunInTransactionAsync<T>(Func<CancellationToken, Task<T>> action, IsolationLevel isolation, CancellationToken cancellationToken)
        {
            await using var tx = await db.Database.BeginTransactionAsync(isolation, cancellationToken);
            var result = await action(cancellationToken);
            await tx.CommitAsync(cancellationToken);
            return result;
        }
    }
}
