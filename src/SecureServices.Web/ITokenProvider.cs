namespace SecureServices.Web;

/// <summary>
/// Extracts the current user's access token for gRPC bearer propagation.
/// Implemented by AuthStateTokenProvider which reads the token stored
/// in the OIDC authentication cookie.
/// </summary>
public interface ITokenProvider
{
    Task<string?> GetTokenAsync();
}
