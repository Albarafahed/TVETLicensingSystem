using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class TrainerService(
        ITrainerRepository repository,
        IInstituteRepository instituteRepository,
        IAuditLogService auditLogService,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork) : ITrainerService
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

        public Task<TrainerDto> CreateAsync(SaveTrainerRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                if (await instituteRepository.GetByIdAsync(request.InstituteId, ct) is null)
                    throw new KeyNotFoundException($"Institute with ID {request.InstituteId} was not found.");

                var entity = new Trainer(request.InstituteId, request.FullName, request.Qualification, request.GraduationDate, request.Phone);
                await repository.AddAsync(entity, ct);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Create", "Trainer", entity.TrainerId.ToString(), "Success", entity.FullName, ct);

                var loaded = await repository.GetByIdAsync(entity.TrainerId, ct);
                return Map(loaded!);
            }, cancellationToken);
        }

        public Task<TrainerDto?> UpdateAsync(int id, SaveTrainerRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null) return null;

                if (await instituteRepository.GetByIdAsync(request.InstituteId, ct) is null)
                    throw new KeyNotFoundException($"Institute with ID {request.InstituteId} was not found.");

                entity.Update(request.InstituteId, request.FullName, request.Qualification, request.GraduationDate, request.Phone, request.IsActive);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Update", "Trainer", id.ToString(), "Success", entity.FullName, ct);

                var loaded = await repository.GetByIdAsync(id, ct);
                return Map(loaded!);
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
                await auditLogService.LogAsync(currentUserService.UserId, "Delete", "Trainer", id.ToString(), "Success", name, ct);
                return true;
            }, cancellationToken);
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
