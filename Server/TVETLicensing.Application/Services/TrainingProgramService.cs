using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services
{
    public sealed class TrainingProgramService(
        ITrainingProgramRepository repository) : ITrainingProgramService
    {
        public async Task<IReadOnlyList<TrainingProgramDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await repository.GetAllAsync(cancellationToken);
            return items.Select(Map).ToList();
        }

        public async Task<TrainingProgramDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? null : Map(item);
        }

        public async Task<TrainingProgramDto> CreateAsync(SaveProgramRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = new TrainingProgram(request.Name, request.ProgramType, request.DurationHours, request.StartDate, request.EndDate);
            await repository.AddAsync(entity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            return Map(entity);
        }

        public async Task<TrainingProgramDto?> UpdateAsync(int id, SaveProgramRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = await repository.GetByIdAsync(id, cancellationToken);
            if (entity is null) return null;

            entity.Update(request.Name, request.ProgramType, request.DurationHours, request.StartDate, request.EndDate, request.IsActive);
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

        private static TrainingProgramDto Map(TrainingProgram x) => new()
        {
            ProgramId = x.ProgramId,
            Name = x.Name,
            ProgramType = x.ProgramType,
            DurationHours = x.DurationHours,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            IsActive = x.IsActive
        };
    }
}
