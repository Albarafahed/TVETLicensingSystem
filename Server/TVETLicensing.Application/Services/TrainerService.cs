using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class TrainerService(
        ITrainerRepository repository,
        IInstituteRepository instituteRepository) : ITrainerService
    {
        public async Task<IReadOnlyList<TrainerDto>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(instituteId, cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<TrainerDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public async Task<TrainerDto> CreateAsync(SaveTrainerRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (await instituteRepository.GetByIdAsync(request.InstituteId, cancellationToken) is null)
                throw new KeyNotFoundException($"Institute with ID {request.InstituteId} was not found.");

            var entity = new Trainer(request.InstituteId, request.FullName, request.Qualification, request.GraduationDate, request.Phone);
            await repository.AddAsync(entity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);

            var loaded = await repository.GetByIdAsync(entity.TrainerId, cancellationToken);
            return Map(loaded!);
        }

        public async Task<TrainerDto?> UpdateAsync(int id, SaveTrainerRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return null;

            if (await instituteRepository.GetByIdAsync(request.InstituteId, cancellationToken) is null)
                throw new KeyNotFoundException($"Institute with ID {request.InstituteId} was not found.");

            entity.Update(request.InstituteId, request.FullName, request.Qualification, request.GraduationDate, request.Phone, request.IsActive);
            await repository.SaveChangesAsync(cancellationToken);

            var loaded = await repository.GetByIdAsync(id, cancellationToken);
            return Map(loaded!);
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

        private static TrainerDto Map(Trainer x) => new()
        {
            TrainerId = x.TrainerId,
            InstituteId = x.InstituteId,
            InstituteName = x.Institute?.Name ?? string.Empty,
            FullName = x.FullName,
            Qualification = x.Qualification,
            GraduationDate = x.GraduationDate,
            Phone = x.Phone,
            IsActive = x.IsActive
        };
    }
}
