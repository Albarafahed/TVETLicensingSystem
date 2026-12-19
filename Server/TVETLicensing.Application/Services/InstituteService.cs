using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class InstituteService(
        IInstituteRepository repository
       ) : IInstituteService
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

        public async Task<InstituteDto> CreateAsync(SaveInstituteRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (await repository.LicenseNumberExistsAsync(request.LicenseNumber.Trim(), null, cancellationToken))
                throw new ConflictException($"License number '{request.LicenseNumber.Trim()}' already exists.");

            var entity = new Institute(
                request.LicenseNumber,
                request.Name,
                request.ManagerName,
                request.Address,
                request.Phone,
                request.LicenseIssueDate,
                request.LicenseExpiryDate,
                request.Notes);

            await repository.AddAsync(entity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);

            return Map(entity);
        }

        public async Task<InstituteDto?> UpdateAsync(int id, SaveInstituteRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return null;

            if (await repository.LicenseNumberExistsAsync(request.LicenseNumber.Trim(), id, cancellationToken))
                throw new ConflictException($"License number '{request.LicenseNumber.Trim()}' already exists.");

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

            await repository.SaveChangesAsync(cancellationToken);

            return Map(entity);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return false;

            var name = entity.Name;
            repository.Remove(entity);
            await repository.SaveChangesAsync(cancellationToken);
            return true;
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
