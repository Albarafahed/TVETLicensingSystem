using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Application.Interfaces.Service
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<UserDto?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<ServiceResult<UserDto>> CreateAsync(SaveUserRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult<UserDto>> UpdateAsync(int userId, SaveUserRequest request, int currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
        Task<UserDto?> UpdateRoleAsync(int userId, UpdateUserRoleRequest request, CancellationToken cancellationToken = default);
        Task<bool> ToggleActiveAsync(int userId, CancellationToken cancellationToken = default);
    }
}
