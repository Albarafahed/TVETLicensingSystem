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
        ITrainingProgramRepository programRepository) : IInstituteProgramService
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

        public async Task<ServiceResult<InstituteProgramDto>> CreateAsync(SaveInstituteProgramRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
                return ServiceResult<InstituteProgramDto>.Fail("Request body is required.", 400);
            if (await instituteRepository.GetByIdAsync(request.InstituteId, cancellationToken) is null)
                return ServiceResult<InstituteProgramDto>.Fail($"Institute with ID {request.InstituteId} was not found.", 404);
            if (await programRepository.GetByIdAsync(request.ProgramId, cancellationToken) is null)
                return ServiceResult<InstituteProgramDto>.Fail($"Program with ID {request.ProgramId} was not found.", 404);
            if (await repository.ExistsPairAsync(request.InstituteId, request.ProgramId, cancellationToken))
                return ServiceResult<InstituteProgramDto>.Fail("This program is already licensed for the selected institute.", 409);

            var entity = new InstituteProgram(request.InstituteId, request.ProgramId, request.LicenseDate, request.ExpiryDate);
            await repository.AddAsync(entity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);

            var loaded = await repository.GetByIdAsync(entity.InstituteProgramId, cancellationToken);
            return ServiceResult<InstituteProgramDto>.Ok(Map(loaded!), 201);
        }

        public async Task<InstituteProgramDto?> UpdateAsync(int id, SaveInstituteProgramRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return null;

            entity.Update(request.LicenseDate, request.ExpiryDate, request.IsActive);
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
