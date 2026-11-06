using Microsoft.AspNetCore.Authentication;

namespace SecureServices.Web;

/// <summary>
/// Retrieves the access token from the authentication cookie.
/// The OIDC handler stores the access_token when SaveTokens = true.
/// This token is then used by gRPC clients via AddCallCredentials.
/// </summary>
public class AuthStateTokenProvider : ITokenProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthStateTokenProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<string?> GetTokenAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
            return null;

        return await httpContext.GetTokenAsync("access_token");
    }
}
