using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class InstituteProgramService(
        IInstituteProgramRepository repository,
        IInstituteRepository instituteRepository,
        ITrainingProgramRepository programRepository,
        IAuditLogService auditLogService,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork) : IInstituteProgramService
    {
        public async Task<IReadOnlyList<InstituteProgramDto>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(instituteId, cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<InstituteProgramDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public Task<ServiceResult<InstituteProgramDto>> CreateAsync(SaveInstituteProgramRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
                return Task.FromResult(ServiceResult<InstituteProgramDto>.Fail("Request body is required.", 400));

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                if (await instituteRepository.GetByIdAsync(request.InstituteId, ct) is null)
                    return ServiceResult<InstituteProgramDto>.Fail($"Institute with ID {request.InstituteId} was not found.", 404);

                if (await programRepository.GetByIdAsync(request.ProgramId, ct) is null)
                    return ServiceResult<InstituteProgramDto>.Fail($"Program with ID {request.ProgramId} was not found.", 404);

                if (await repository.ExistsPairAsync(request.InstituteId, request.ProgramId, ct))
                    return ServiceResult<InstituteProgramDto>.Fail("This program is already licensed for the selected institute.", 409);

                var entity = new InstituteProgram(request.InstituteId, request.ProgramId, request.LicenseDate, request.ExpiryDate);
                await repository.AddAsync(entity, ct);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Create", "InstituteProgram", entity.InstituteProgramId.ToString(), "Success", null, ct);

                var loaded = await repository.GetByIdAsync(entity.InstituteProgramId, ct);
                return ServiceResult<InstituteProgramDto>.Ok(Map(loaded!), 201);
            }, cancellationToken);
        }

        public Task<InstituteProgramDto?> UpdateAsync(int id, SaveInstituteProgramRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null) return null;

                entity.Update(request.LicenseDate, request.ExpiryDate, request.IsActive);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Update", "InstituteProgram", id.ToString(), "Success", null, ct);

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

                repository.Remove(entity);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Delete", "InstituteProgram", id.ToString(), "Success", null, ct);
                return true;
            }, cancellationToken);
        }

        private static InstituteProgramDto Map(InstituteProgram x) => new()
        {
            InstituteProgramId = x.InstituteProgramId,
            InstituteId = x.InstituteId,
            InstituteName = x.Institute?.Name ?? string.Empty,
            ProgramId = x.ProgramId,
            ProgramName = x.Program?.Name ?? string.Empty,
            ProgramType = x.Program?.ProgramType ?? string.Empty,
            LicenseDate = x.LicenseDate,
            ExpiryDate = x.ExpiryDate,
            IsActive = x.IsActive
        };
    }
}
