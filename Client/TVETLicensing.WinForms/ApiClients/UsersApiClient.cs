using System.Net;
using System.Net.Http.Json;

namespace TVETLicensing.WinForms.ApiClients;

public sealed class UsersApiClient(ApiSession session) : ResourceApiClient<UserDto>(session, "Users")
{
    /// <summary>Admin only.</summary>
    public Task<List<UserDto>> GetAllAsync() => ListAsync();

    public async Task<UserDto?> GetMeAsync()
    {
        using var res = await Session.SendWithRefreshAsync(() => Session.Http.GetAsync("api/Users/Me"));
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return await res.Content.ReadFromJsonAsync<UserDto>();
    }

    public Task<UserDto> SaveAsync(int id, SaveUserRequest request) => SaveCoreAsync(id, request);

    /// <summary>Admin only. The API refuses to demote the last active administrator.</summary>
    public async Task<UserDto?> UpdateRoleAsync(int userId, string role)
    {
        using var res = await Session.SendWithRefreshAsync(() =>
            Session.Http.PutAsJsonAsync($"api/Users/{userId}/Role", new { Role = role }));
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return await res.Content.ReadFromJsonAsync<UserDto>();
    }

    /// <summary>Admin only. Returns false when the user does not exist.</summary>
    public async Task<bool> ToggleActiveAsync(int userId)
    {
        using var res = await Session.SendWithRefreshAsync(() => Session.Http.PostAsync($"api/Users/{userId}/ToggleActive", null));
        if (res.StatusCode == HttpStatusCode.NotFound) return false;
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return true;
    }
}
