using System.Net;
using System.Net.Http.Json;

namespace TVETLicensing.WinForms.ApiClients;

/// <summary>
/// Shared GET / POST / PUT / DELETE plumbing for the REST resources of the API
/// (api/{route}/All, api/{route}/{id}, api/{route}).
/// </summary>
public abstract class ResourceApiClient<TDto>(ApiSession session, string route) where TDto : class
{
    protected ApiSession Session { get; } = session;
    protected string Route { get; } = route;

    protected async Task<List<TDto>> ListAsync(params (string Name, int? Value)[] query)
    {
        var url = ApiSession.BuildUrl($"api/{Route}/All", query);
        using var res = await Session.SendWithRefreshAsync(() => Session.Http.GetAsync(url));
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return await res.Content.ReadFromJsonAsync<List<TDto>>() ?? [];
    }

    /// <summary>Returns null when the item does not exist (404).</summary>
    public async Task<TDto?> GetByIdAsync(int id)
    {
        using var res = await Session.SendWithRefreshAsync(() => Session.Http.GetAsync($"api/{Route}/{id}"));
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return await res.Content.ReadFromJsonAsync<TDto>();
    }

    /// <summary>Creates when <paramref name="id"/> is zero or less, otherwise updates.</summary>
    protected async Task<TDto> SaveCoreAsync(int id, object payload)
    {
        using var res = await Session.SendWithRefreshAsync(() =>
            id <= 0
                ? Session.Http.PostAsJsonAsync($"api/{Route}", payload)
                : Session.Http.PutAsJsonAsync($"api/{Route}/{id}", payload));
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return (await res.Content.ReadFromJsonAsync<TDto>())!;
    }

    /// <summary>Returns false when the item does not exist (404).</summary>
    protected async Task<bool> DeleteCoreAsync(int id)
    {
        using var res = await Session.SendWithRefreshAsync(() => Session.Http.DeleteAsync($"api/{Route}/{id}"));
        if (res.StatusCode == HttpStatusCode.NotFound) return false;
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        return true;
    }
}
