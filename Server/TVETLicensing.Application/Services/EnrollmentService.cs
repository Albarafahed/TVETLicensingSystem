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
        IInstituteProgramRepository instituteProgramRepository)
        : IEnrollmentService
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

        public async Task<EnrollmentDto> CreateAsync(SaveEnrollmentRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            await EnsureReferencesAsync(request.TraineeId, request.InstituteProgramId, null, cancellationToken);

            var entity = new Enrollment(request.TraineeId, request.InstituteProgramId, request.EnrollmentDate, request.CompletionDate, request.AttendedHours, request.Status, request.WithdrawnDate, request.WithdrawalReason);
            await repository.AddAsync(entity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);

            var loaded = await repository.GetByIdAsync(entity.EnrollmentId, cancellationToken);
            return Map(loaded!);
        }

        public async Task<EnrollmentDto?> UpdateAsync(int id, SaveEnrollmentRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return null;

            await EnsureReferencesAsync(request.TraineeId, request.InstituteProgramId, id, cancellationToken);

            entity.Update(request.TraineeId, request.InstituteProgramId, request.EnrollmentDate, request.CompletionDate, request.AttendedHours, request.Status, request.WithdrawnDate, request.WithdrawalReason);
            await repository.SaveChangesAsync(cancellationToken);

            var loaded = await repository.GetByIdAsync(id, cancellationToken);
            return Map(loaded!);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return false;
            repository.Remove(entity);
            await repository.SaveChangesAsync(cancellationToken);
            return true;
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
