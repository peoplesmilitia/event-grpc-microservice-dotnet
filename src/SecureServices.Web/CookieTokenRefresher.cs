using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace SecureServices.Web;

/// <summary>
/// Silently refreshes the access token before it expires.
///
/// ASP.NET Core's OIDC middleware stores tokens in the authentication cookie
/// (when SaveTokens = true) but does NOT refresh them automatically.
/// This handler runs on each authenticated request and calls the provider's
/// standard /connect/token endpoint when the access token is near expiry.
///
/// Pre-built infrastructure -- students should not need to modify this file.
/// </summary>
public static class CookieTokenRefresher
{
    // Must stay well below the provider's access-token lifetime (5 minutes on the CampusHub
    // AuthServer). At 5 minutes every request refreshed, two concurrent requests (a page load
    // plus Blazor's disconnect beacon, or parallel SignalR negotiates) redeemed the same
    // one-time refresh token, the AuthServer revoked the chain, and the user was signed out.
    private static readonly TimeSpan RefreshBuffer = TimeSpan.FromMinutes(1);

    public static async Task ValidateOrRefreshTokenAsync(
        CookieValidatePrincipalContext context)
    {
        if (context.Principal?.Identity?.IsAuthenticated != true)
            return;

        var expiresAtValue = context.Properties.GetTokenValue("expires_at");
        if (expiresAtValue is null
            || !DateTimeOffset.TryParse(expiresAtValue, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var expiresAt))
        {
            return;
        }

        // Only refresh when the token is within the buffer window
        if (DateTimeOffset.UtcNow + RefreshBuffer < expiresAt)
            return;

        var refreshToken = context.Properties.GetTokenValue("refresh_token");
        if (string.IsNullOrEmpty(refreshToken))
        {
            // No refresh token available -- force re-login
            context.RejectPrincipal();
            return;
        }

        var configuration = context.HttpContext.RequestServices
            .GetRequiredService<IConfiguration>();

        var authority = configuration["Oidc:Authority"]!;
        var clientId = configuration["Oidc:ClientId"]!;
        var clientSecret = configuration["Oidc:ClientSecret"]!;

        var httpClientFactory = context.HttpContext.RequestServices
            .GetRequiredService<IHttpClientFactory>();
        var httpClient = httpClientFactory.CreateClient();

        var tokenEndpoint = $"{authority.TrimEnd('/')}/connect/token";

        var tokenRequest = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
            ["refresh_token"] = refreshToken
        });

        var response = await httpClient.PostAsync(tokenEndpoint, tokenRequest);

        if (!response.IsSuccessStatusCode)
        {
            // Refresh failed -- force re-login
            context.RejectPrincipal();
            return;
        }

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        var newAccessToken = root.GetProperty("access_token").GetString()!;
        var newExpiresIn = root.GetProperty("expires_in").GetInt32();
        var newRefreshToken = root.TryGetProperty("refresh_token", out var rt)
            ? rt.GetString()!
            : refreshToken; // the provider may or may not rotate the refresh token

        var newExpiresAt = DateTimeOffset.UtcNow
            .AddSeconds(newExpiresIn)
            .ToString("o", CultureInfo.InvariantCulture);

        context.Properties.StoreTokens(
        [
            new AuthenticationToken { Name = "access_token", Value = newAccessToken },
            new AuthenticationToken { Name = "refresh_token", Value = newRefreshToken },
            new AuthenticationToken { Name = "expires_at", Value = newExpiresAt }
        ]);

        // Renew the cookie so updated tokens are persisted
        context.ShouldRenew = true;
    }
}
