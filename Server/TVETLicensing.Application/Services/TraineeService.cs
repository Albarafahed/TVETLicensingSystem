using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class TraineeService(
        ITraineeRepository repository) : ITraineeService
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

        public async Task<TraineeDto> CreateAsync(SaveTraineeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            await EnsureNationalNoIsUniqueAsync(request.NationalNo, null, cancellationToken);

            var entity = new Trainee(request.NationalNo, request.FullName, request.Address, request.Phone);
            await repository.AddAsync(entity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            return Map(entity);
        }

        public async Task<TraineeDto?> UpdateAsync(int id, SaveTraineeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return null;

            await EnsureNationalNoIsUniqueAsync(request.NationalNo, id, cancellationToken);

            entity.Update(request.NationalNo, request.FullName, request.Address, request.Phone);
            await repository.SaveChangesAsync(cancellationToken);
            return Map(entity);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return false;
            var name = entity.FullName;
            repository.Remove(entity);
            await repository.SaveChangesAsync(cancellationToken);
            return true;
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
