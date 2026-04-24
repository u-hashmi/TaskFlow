using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using TaskFlow.Client.Services;

namespace TaskFlow.Client.Auth;

public class JwtAuthStateProvider(IJSRuntime js, TaskFlowApiService api) : AuthenticationStateProvider
{
    private const string AccessKey = "tf_access";
    private const string RefreshKey = "tf_refresh";

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await js.InvokeAsync<string?>("localStorage.getItem", AccessKey);
        if (string.IsNullOrWhiteSpace(token))
            return Unauthenticated();

        if (IsExpired(token))
        {
            var refreshed = await TryRefreshAsync();
            if (refreshed is null) return Unauthenticated();
            token = refreshed;
        }

        api.SetToken(token);
        var claims = ParseClaims(token);
        var identity = new ClaimsIdentity(claims, "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public async Task LoginAsync(string accessToken, string refreshToken)
    {
        await js.InvokeVoidAsync("localStorage.setItem", AccessKey, accessToken);
        await js.InvokeVoidAsync("localStorage.setItem", RefreshKey, refreshToken);
        api.SetToken(accessToken);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", AccessKey);
        await js.InvokeVoidAsync("localStorage.removeItem", RefreshKey);
        api.SetToken(null);
        NotifyAuthenticationStateChanged(Task.FromResult(Unauthenticated()));
    }

    private async Task<string?> TryRefreshAsync()
    {
        var refresh = await js.InvokeAsync<string?>("localStorage.getItem", RefreshKey);
        if (refresh is null) return null;
        var response = await api.RefreshAsync(refresh);
        if (response is null) return null;
        await js.InvokeVoidAsync("localStorage.setItem", AccessKey, response.AccessToken);
        await js.InvokeVoidAsync("localStorage.setItem", RefreshKey, response.RefreshToken);
        return response.AccessToken;
    }

    private static bool IsExpired(string jwt)
    {
        try
        {
            var claims = ParseClaimsDict(jwt);
            if (!claims.TryGetValue("exp", out var expEl)) return true;
            var exp = expEl.GetInt64();
            return DateTimeOffset.FromUnixTimeSeconds(exp) < DateTimeOffset.UtcNow;
        }
        catch { return true; }
    }

    private static IEnumerable<Claim> ParseClaims(string jwt)
    {
        var dict = ParseClaimsDict(jwt);
        return dict.Select(kvp =>
        {
            var value = kvp.Value.ValueKind == JsonValueKind.String
                ? kvp.Value.GetString()!
                : kvp.Value.ToString();
            return new Claim(kvp.Key, value);
        });
    }

    private static Dictionary<string, JsonElement> ParseClaimsDict(string jwt)
    {
        var parts = jwt.Split('.');
        if (parts.Length < 2) return [];
        var payload = parts[1];
        var padded = payload.Length % 4 == 0 ? payload : payload + new string('=', 4 - payload.Length % 4);
        var json = Encoding.UTF8.GetString(Convert.FromBase64String(padded.Replace('-', '+').Replace('_', '/')));
        return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) ?? [];
    }

    private static AuthenticationState Unauthenticated() =>
        new(new ClaimsPrincipal(new ClaimsIdentity()));
}
