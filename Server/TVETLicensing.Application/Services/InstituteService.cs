using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class InstituteService(
        IInstituteRepository repository,
        IAuditLogService auditLogService,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork) : IInstituteService
    {
        public async Task<IReadOnlyList<InstituteDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<InstituteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public Task<InstituteDto> CreateAsync(
            SaveInstituteRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var licenseNumber = request.LicenseNumber.Trim();

                if (await repository.LicenseNumberExistsAsync(licenseNumber, null, ct))
                    throw new ConflictException(
                        $"License number '{licenseNumber}' already exists.");

                var entity = new Institute(
                    request.LicenseNumber,
                    request.Name,
                    request.ManagerName,
                    request.Address,
                    request.Phone,
                    request.LicenseIssueDate,
                    request.LicenseExpiryDate,
                    request.Notes);

                await repository.AddAsync(entity, ct);
                await repository.SaveChangesAsync(ct);

                await auditLogService.LogAsync(
                    currentUserService.UserId,
                    "Create",
                    "Institute",
                    entity.InstituteId.ToString(),
                    "Success",
                    entity.Name,
                    ct);

                return Map(entity);
            }, cancellationToken);
        }

        public Task<InstituteDto?> UpdateAsync(
            int id,
            SaveInstituteRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            return unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await repository.GetByIdAsync(id, ct);
                if (entity is null)
                    return null;

                var licenseNumber = request.LicenseNumber.Trim();

                if (await repository.LicenseNumberExistsAsync(licenseNumber, id, ct))
                    throw new ConflictException(
                        $"License number '{licenseNumber}' already exists.");

                entity.Update(
                    request.LicenseNumber,
                    request.Name,
                    request.ManagerName,
                    request.Address,
                    request.Phone,
                    request.LicenseIssueDate,
                    request.LicenseExpiryDate,
                    request.Notes,
                    request.IsActive);

                await repository.SaveChangesAsync(ct);

                await auditLogService.LogAsync(
                    currentUserService.UserId,
                    "Update",
                    "Institute",
                    entity.InstituteId.ToString(),
                    "Success",
                    entity.Name,
                    ct);

                return Map(entity);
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

                var name = entity.Name;

                repository.Remove(entity);
                await repository.SaveChangesAsync(ct);

                await auditLogService.LogAsync(
                    currentUserService.UserId,
                    "Delete",
                    "Institute",
                    id.ToString(),
                    "Success",
                    name,
                    ct);

                return true;
            }, cancellationToken);
        }



        private static InstituteDto Map(Institute x) => new()
        {
            InstituteId = x.InstituteId,
            LicenseNumber = x.LicenseNumber,
            Name = x.Name,
            ManagerName = x.ManagerName,
            Address = x.Address,
            Phone = x.Phone,
            LicenseIssueDate = x.LicenseIssueDate,
            LicenseExpiryDate = x.LicenseExpiryDate,
            IsActive = x.IsActive,
            Notes = x.Notes
        };
    }
}
