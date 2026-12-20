using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class EnrollmentService(
        IEnrollmentRepository repository,
        ITraineeRepository traineeRepository,
        IInstituteProgramRepository instituteProgramRepository,
        IAuditLogService auditLogService,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork) : IEnrollmentService
    {
        public async Task<IReadOnlyList<EnrollmentDto>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(instituteId, traineeId, cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<EnrollmentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public Task<EnrollmentDto> CreateAsync(
            SaveEnrollmentRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                await EnsureReferencesAsync(
                    request.TraineeId,
                    request.InstituteProgramId,
                    null,
                    ct);

                var entity = new Enrollment(
                    request.TraineeId,
                    request.InstituteProgramId,
                    request.EnrollmentDate,
                    request.CompletionDate,
                    request.AttendedHours,
                    request.Status,
                    request.WithdrawnDate,
                    request.WithdrawalReason);

                await repository.AddAsync(entity, ct);
                await repository.SaveChangesAsync(ct);

                await auditLogService.LogAsync(
                    currentUserService.UserId,
                    "Create",
                    "Enrollment",
                    entity.EnrollmentId.ToString(),
                    "Success",
                    null,
                    ct);

                var loaded = await repository.GetByIdAsync(entity.EnrollmentId, ct);
                return Map(loaded!);
            }, cancellationToken);
        }

        public Task<EnrollmentDto?> UpdateAsync(
            int id,
            SaveEnrollmentRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null)
                    return null;

                await EnsureReferencesAsync(
                    request.TraineeId,
                    request.InstituteProgramId,
                    id,
                    ct);

                entity.Update(
                    request.TraineeId,
                    request.InstituteProgramId,
                    request.EnrollmentDate,
                    request.CompletionDate,
                    request.AttendedHours,
                    request.Status,
                    request.WithdrawnDate,
                    request.WithdrawalReason);

                await repository.SaveChangesAsync(ct);

                await auditLogService.LogAsync(
                    currentUserService.UserId,
                    "Update",
                    "Enrollment",
                    id.ToString(),
                    "Success",
                    request.Status,
                    ct);

                var loaded = await repository.GetByIdAsync(id, ct);
                return Map(loaded!);
            }, cancellationToken);
        }

        public Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null)
                    return false;

                repository.Remove(entity);
                await repository.SaveChangesAsync(ct);

                await auditLogService.LogAsync(
                    currentUserService.UserId,
                    "Delete",
                    "Enrollment",
                    id.ToString(),
                    "Success",
                    null,
                    ct);

                return true;
            }, cancellationToken);
        }


        private async Task EnsureReferencesAsync(int traineeId, int instituteProgramId, int? excludeEnrollmentId, CancellationToken ct)
        {
            if (await traineeRepository.GetByIdAsync(traineeId, ct) is null)
                throw new KeyNotFoundException($"Trainee with ID {traineeId} was not found.");

            var program = await instituteProgramRepository.GetByIdAsync(instituteProgramId, ct)
                ?? throw new KeyNotFoundException($"Institute program with ID {instituteProgramId} was not found.");

            LicenseRules.EnsureProgramLicenseIsValid(program, LicenseRules.Today());

            if (await repository.ExistsPairAsync(traineeId, instituteProgramId, excludeEnrollmentId, ct))
                throw new ConflictException("Trainee is already enrolled in this institute program.");
        }

        private static EnrollmentDto Map(Enrollment x) => new()
        {
            EnrollmentId = x.EnrollmentId,
            TraineeId = x.TraineeId,
            TraineeName = x.Trainee?.FullName ?? string.Empty,
            InstituteProgramId = x.InstituteProgramId,
            InstituteId = x.InstituteProgram?.InstituteId ?? 0,
            InstituteName = x.InstituteProgram?.Institute?.Name ?? string.Empty,
            ProgramId = x.InstituteProgram?.ProgramId ?? 0,
            ProgramName = x.InstituteProgram?.Program?.Name ?? string.Empty,
            EnrollmentDate = x.EnrollmentDate,
            CompletionDate = x.CompletionDate,
            AttendedHours = x.AttendedHours,
            Status = x.Status,
            WithdrawnDate = x.WithdrawnDate,
            WithdrawalReason = x.WithdrawalReason
        };
    }
}
