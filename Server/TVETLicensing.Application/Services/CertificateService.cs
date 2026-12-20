using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class CertificateService(
        ICertificateRepository repository,
        IEnrollmentRepository enrollmentRepository,
        IAuditLogService auditLogService, IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService) : ICertificateService
    {
        public async Task<IReadOnlyList<CertificateDto>> GetAllAsync(int? instituteId = null, int? traineeId = null, CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(instituteId, traineeId, cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<CertificateDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public async Task<CertificateDto?> GetByNumberAsync(string certificateNumber, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByNumberAsync(certificateNumber.Trim(), cancellationToken);
            return item is null ? null : Map(item);
        }
        public Task<CertificateDto> CreateAsync(SaveCertificateRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                await EnsureCertificateIsIssuableAsync(request.CertificateNumber, request.EnrollmentId, request.ResultStatus, null, ct);

                var entity = new Certificate(request.CertificateNumber, request.EnrollmentId, request.Score, request.GradeValuation, request.ResultStatus, request.IssueDate, request.AccreditationDate, request.IsAccredited);
                await repository.AddAsync(entity, ct);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Create", "Certificate", entity.CertificateId.ToString(), "Success", entity.CertificateNumber, ct);

                var loaded = await repository.GetByIdAsync(entity.CertificateId, ct);
                return Map(loaded!);
            }, cancellationToken);
        }

        public Task<CertificateDto?> UpdateAsync(int id, SaveCertificateRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null) return null;

                await EnsureCertificateIsIssuableAsync(request.CertificateNumber, request.EnrollmentId, request.ResultStatus, id, ct);

                entity.Update(request.CertificateNumber, request.EnrollmentId, request.Score, request.GradeValuation, request.ResultStatus, request.IssueDate, request.AccreditationDate, request.IsAccredited);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Update", "Certificate", id.ToString(), "Success", entity.CertificateNumber, ct);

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

                var number = entity.CertificateNumber;
                repository.Remove(entity);
                await repository.SaveChangesAsync(ct);
                await auditLogService.LogAsync(currentUserService.UserId, "Delete", "Certificate", id.ToString(), "Success", number, ct);
                return true;
            }, cancellationToken);
        }

        private async Task EnsureCertificateIsIssuableAsync(
            string certificateNumber, int enrollmentId, string resultStatus, int? excludeCertificateId, CancellationToken ct)
        {
            var number = certificateNumber.Trim();
            var sameNumber = await repository.GetByNumberAsync(number, ct);
            if (sameNumber is not null && sameNumber.CertificateId != excludeCertificateId)
                throw new ConflictException($"Certificate number '{number}' already exists.");

            var enrollment = await enrollmentRepository.GetByIdAsync(enrollmentId, ct)
                ?? throw new KeyNotFoundException($"Enrollment with ID {enrollmentId} was not found.");

            if (enrollment.Status != "Completed")
                throw new ConflictException("Certificates can only be issued for completed enrollments.");

            LicenseRules.EnsureProgramLicenseIsValid(enrollment.InstituteProgram, LicenseRules.Today());

            if (string.Equals(resultStatus?.Trim(), "Passed", StringComparison.Ordinal))
            {
                var requiredHours = enrollment.InstituteProgram.Program.DurationHours * LicenseRules.MinAttendanceRatio;
                if (enrollment.AttendedHours < requiredHours)
                    throw new ConflictException($"Attendance is below the required minimum of {requiredHours:0.##} hours for a passing result.");
            }

            var existingForEnrollment = await repository.GetByEnrollmentIdAsync(enrollmentId, ct);
            if (existingForEnrollment is not null && existingForEnrollment.CertificateId != excludeCertificateId)
                throw new ConflictException("This enrollment already has a certificate.");
        }

        private static CertificateDto Map(Certificate x) => new()
        {
            CertificateId = x.CertificateId,
            CertificateNumber = x.CertificateNumber,
            EnrollmentId = x.EnrollmentId,
            TraineeId = x.Enrollment?.TraineeId ?? 0,
            TraineeName = x.Enrollment?.Trainee?.FullName ?? string.Empty,
            InstituteName = x.Enrollment?.InstituteProgram?.Institute?.Name ?? string.Empty,
            ProgramName = x.Enrollment?.InstituteProgram?.Program?.Name ?? string.Empty,
            Score = x.Score,
            GradeValuation = x.GradeValuation,
            ResultStatus = x.ResultStatus,
            IssueDate = x.IssueDate,
            AccreditationDate = x.AccreditationDate,
            IsAccredited = x.IsAccredited
        };
    }
}
