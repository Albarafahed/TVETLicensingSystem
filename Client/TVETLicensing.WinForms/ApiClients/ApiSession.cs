using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace TVETLicensing.WinForms.ApiClients;

/// <summary>
/// Holds the HTTP client, the JWT pair and the signed-in user.
/// Every API client goes through this class so that token refresh and error handling live in one place.
/// </summary>
public sealed class ApiSession : IDisposable
{
    /// <summary>Default API address (matches launchSettings.json of the API). Override with TVET_API_BASE_URL.</summary>
    public const string DefaultBaseUrl = "https://localhost:7001/";

    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public HttpClient Http { get; }
    public string AccessToken { get; private set; } = string.Empty;
    public string RefreshToken { get; private set; } = string.Empty;
    public UserDto? CurrentUser { get; private set; }

    public bool IsAdmin => IsRole("Admin");
    public bool IsViewer => IsRole("Viewer");

    /// <summary>Admin and Staff can create and edit. Viewer is read-only.</summary>
    public bool CanWrite => IsRole("Admin") || IsRole("Staff");

    /// <summary>Only Admin can delete.</summary>
    public bool CanDelete => IsRole("Admin");

    private bool IsRole(string role) =>
        string.Equals(CurrentUser?.Role, role, StringComparison.OrdinalIgnoreCase);

    /// <summary>Builds a relative URL, skipping query parameters that are null.</summary>
    public static string BuildUrl(string path, params (string Name, int? Value)[] query)
    {
        var parts = query.Where(q => q.Value.HasValue)
                         .Select(q => $"{Uri.EscapeDataString(q.Name)}={q.Value!.Value}")
                         .ToList();
        return parts.Count == 0 ? path : $"{path}?{string.Join('&', parts)}";
    }

    public static string ResolveBaseUrl()
    {
        var fromEnv = Environment.GetEnvironmentVariable("TVET_API_BASE_URL");
        var url = string.IsNullOrWhiteSpace(fromEnv) ? DefaultBaseUrl : fromEnv.Trim();
        return url.EndsWith('/') ? url : url + "/";
    }

    public ApiSession(string? baseUrl = null)
    {
        Http = new HttpClient
        {
            BaseAddress = new Uri(string.IsNullOrWhiteSpace(baseUrl) ? ResolveBaseUrl() : baseUrl),
            Timeout = TimeSpan.FromSeconds(60)
        };
    }

    public void SetAuth(AuthResponseDto auth)
    {
        AccessToken = auth.AccessToken;
        RefreshToken = auth.RefreshToken;
        CurrentUser = auth.User;
        Http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
    }

    /// <summary>Keeps the cached user (name, role) in sync after the user edits their own profile.</summary>
    public void UpdateCurrentUser(UserDto user)
    {
        if (CurrentUser is not null && CurrentUser.UserId == user.UserId)
            CurrentUser = user;
    }

    public void Clear()
    {
        AccessToken = string.Empty;
        RefreshToken = string.Empty;
        CurrentUser = null;
        Http.DefaultRequestHeaders.Authorization = null;
    }

    /// <summary>
    /// Refreshes the tokens unless another request already rotated them.
    /// The server treats reuse of an old refresh token as theft and revokes every session,
    /// so concurrent 401s must not each send the same refresh token.
    /// </summary>
    private async Task<bool> RefreshIfStaleAsync(string staleAccessToken)
    {
        await _refreshLock.WaitAsync();
        try
        {
            if (!string.Equals(AccessToken, staleAccessToken, StringComparison.Ordinal) && AccessToken.Length > 0)
                return true;

            if (string.IsNullOrWhiteSpace(RefreshToken)) return false;

            using var response = await Http.PostAsJsonAsync("api/Auth/Refresh", new { RefreshToken });
            if (!response.IsSuccessStatusCode) return false;

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (auth is null) return false;

            SetAuth(auth);
            return true;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    /// <summary>Sends a request without token refresh (login, register, logout) and turns network failures into readable errors.</summary>
    public async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> requestFunc)
    {
        try
        {
            return await requestFunc();
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"تعذر الاتصال بالخادم ({Http.BaseAddress}). تأكد من تشغيل الـ API.", ex);
        }
        catch (TaskCanceledException ex) when (!ex.CancellationToken.IsCancellationRequested)
        {
            throw new InvalidOperationException("انتهت مهلة الاتصال بالخادم.", ex);
        }
    }

    /// <summary>Sends an authorized request. On 401 it refreshes the token once and retries.</summary>
    public async Task<HttpResponseMessage> SendWithRefreshAsync(Func<Task<HttpResponseMessage>> requestFunc)
    {
        var tokenUsed = AccessToken;
        var response = await SendAsync(requestFunc);
        if (response.StatusCode == HttpStatusCode.Unauthorized && await RefreshIfStaleAsync(tokenUsed))
        {
            response.Dispose();
            response = await SendAsync(requestFunc);
        }
        return response;
    }

    /// <summary>Throws an exception with the server's message when the response is not successful.</summary>
    public static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var message = await ReadProblemMessageAsync(response);
        throw new InvalidOperationException(message);
    }

    private static async Task<string> ReadProblemMessageAsync(HttpResponseMessage response)
    {
        var fallback = response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "انتهت الجلسة أو بيانات الدخول غير صحيحة.",
            HttpStatusCode.Forbidden => "ليست لديك صلاحية لتنفيذ هذه العملية.",
            HttpStatusCode.NotFound => "العنصر المطلوب غير موجود.",
            _ => $"فشل الطلب ({(int)response.StatusCode} {response.ReasonPhrase})."
        };

        try
        {
            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body)) return fallback;

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return fallback;

            // Model-validation failures (400) list every field error under "errors".
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var messages = new List<string>();
                foreach (var field in errors.EnumerateObject())
                {
                    if (field.Value.ValueKind != JsonValueKind.Array) continue;
                    foreach (var item in field.Value.EnumerateArray())
                    {
                        var text = item.GetString();
                        if (!string.IsNullOrWhiteSpace(text) && !messages.Contains(text))
                            messages.Add(text);
                    }
                }
                if (messages.Count > 0) return string.Join(Environment.NewLine, messages);
            }

            foreach (var key in new[] { "detail", "title", "message" })
            {
                if (root.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(value.GetString()))
                    return value.GetString()!;
            }
        }
        catch (JsonException)
        {
            // Body is not JSON; use the fallback below.
        }
        return fallback;
    }

    public void Dispose()
    {
        Http.Dispose();
        _refreshLock.Dispose();
    }
}
