using System.Net.Http.Json;

namespace TVETLicensing.WinForms.ApiClients;

public sealed class AuthApiClient(ApiSession session)
{
    public async Task<AuthResponseDto> LoginAsync(string username, string password)
    {
        using var res = await session.SendAsync(() =>
            session.Http.PostAsJsonAsync("api/Auth/Login", new { Username = username, Password = password }));
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        var auth = (await res.Content.ReadFromJsonAsync<AuthResponseDto>())!;
        session.SetAuth(auth);
        return auth;
    }

    /// <summary>The API only allows this while no users exist: the first account becomes Admin.</summary>
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequest request)
    {
        using var res = await session.SendAsync(() => session.Http.PostAsJsonAsync("api/Auth/Register", request));
        await ApiSession.EnsureSuccessOrThrowAsync(res);
        var auth = (await res.Content.ReadFromJsonAsync<AuthResponseDto>())!;
        session.SetAuth(auth);
        return auth;
    }

    /// <summary>Revokes the refresh token on the server, then clears the local session.</summary>
    public async Task LogoutAsync()
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(session.RefreshToken))
            {
                var refreshToken = session.RefreshToken;
                using var res = await session.SendAsync(() =>
                    session.Http.PostAsJsonAsync("api/Auth/Logout", new { RefreshToken = refreshToken }));
            }
        }
        finally
        {
            session.Clear();
        }
    }
}
