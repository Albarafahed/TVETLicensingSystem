using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Exceptions;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class FeeBondService(
        IFeeBondRepository repository,
        IInstituteProgramRepository instituteProgramRepository) : IFeeBondService
    {
        public async Task<IReadOnlyList<FeeBondDto>> GetAllAsync(int? instituteId = null, CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(instituteId, cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<FeeBondDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public async Task<FeeBondDto> CreateAsync(SaveFeeBondRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            await EnsureBondIsValidAsync(request.BondNumber, request.InstituteProgramId, null, cancellationToken);

            var entity = new FeeBond(request.BondNumber, request.InstituteProgramId, request.BondDate, request.Amount, request.Description, 1);
            await repository.AddAsync(entity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);

            var loaded = await repository.GetByIdAsync(entity.FeeBondId, cancellationToken);
            return Map(loaded!);
        }

        public async Task<FeeBondDto?> UpdateAsync(int id, SaveFeeBondRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return null;

            await EnsureBondIsValidAsync(request.BondNumber, request.InstituteProgramId, id, cancellationToken);

            entity.Update(request.BondNumber, request.InstituteProgramId, request.BondDate, request.Amount, request.Description);
            await repository.SaveChangesAsync(cancellationToken);

            var loaded = await repository.GetByIdAsync(id, cancellationToken);
            return Map(loaded!);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return false;
            var number = entity.BondNumber;
            repository.Remove(entity);
            await repository.SaveChangesAsync(cancellationToken);
            return true;
        }

        private async Task EnsureBondIsValidAsync(string bondNumber, int instituteProgramId, int? excludeFeeBondId, CancellationToken ct)
        {
            var program = await instituteProgramRepository.GetByIdAsync(instituteProgramId, ct)
                ?? throw new KeyNotFoundException($"Institute program with ID {instituteProgramId} was not found.");

            LicenseRules.EnsureProgramLicenseIsValid(program, LicenseRules.Today());

            if (await repository.BondNumberExistsAsync(bondNumber.Trim(), excludeFeeBondId, ct))
                throw new ConflictException($"Fee bond number '{bondNumber.Trim()}' already exists.");
        }

        private static FeeBondDto Map(FeeBond x) => new()
        {
            FeeBondId = x.FeeBondId,
            BondNumber = x.BondNumber,
            InstituteProgramId = x.InstituteProgramId,
            InstituteName = x.InstituteProgram?.Institute?.Name ?? string.Empty,
            ProgramName = x.InstituteProgram?.Program?.Name ?? string.Empty,
            BondDate = x.BondDate,
            Amount = x.Amount,
            Description = x.Description
        };
    }
}
