using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class TraineeService(
        ITraineeRepository repository,
        IAuditLogService auditLogService,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork) : ITraineeService
    {
        public async Task<IReadOnlyList<TraineeDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<TraineeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public async Task<TraineeDto?> GetByNationalNoAsync(string nationalNo, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByNationalNoAsync(nationalNo.Trim(), cancellationToken);
            return item is null ? null : Map(item);
        }

        public Task<TraineeDto> CreateAsync(SaveTraineeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                await EnsureNationalNoIsUniqueAsync(request.NationalNo, null, ct);

                var entity = new Trainee(request.NationalNo, request.FullName, request.Address, request.Phone);
                await repository.AddAsync(entity, ct);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Create", "Trainee", entity.TraineeId.ToString(), "Success", entity.FullName, ct);
                return Map(entity);
            }, cancellationToken);
        }

        public Task<TraineeDto?> UpdateAsync(int id, SaveTraineeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null) return null;

                await EnsureNationalNoIsUniqueAsync(request.NationalNo, id, ct);

                entity.Update(request.NationalNo, request.FullName, request.Address, request.Phone);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Update", "Trainee", id.ToString(), "Success", entity.FullName, ct);
                return Map(entity);
            }, cancellationToken);
        }

        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null) return false;

                var name = entity.FullName;
                repository.Remove(entity);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Delete", "Trainee", id.ToString(), "Success", name, ct);
                return true;
            }, cancellationToken);
        }

        private async Task EnsureNationalNoIsUniqueAsync(string? nationalNo, int? excludeTraineeId, CancellationToken ct)
        {
            var value = string.IsNullOrWhiteSpace(nationalNo) ? null : nationalNo.Trim();
            if (value is null) return;

            var existing = await repository.GetByNationalNoAsync(value, ct);
            if (existing is not null && existing.TraineeId != excludeTraineeId)
                throw new ConflictException($"A trainee with national number '{value}' already exists.");
        }

        private static TraineeDto Map(Trainee x) => new()
        {
            TraineeId = x.TraineeId,
            NationalNo = x.NationalNo,
            FullName = x.FullName,
            Address = x.Address,
            Phone = x.Phone
        };
    }
}
