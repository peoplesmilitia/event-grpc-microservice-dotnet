using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using SecureServices.Shared.Protos;
using SecureServices.Web;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------
// Blazor Server
// -----------------------------------------------------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// -----------------------------------------------------------------
// Authentication: OIDC against the CampusHub AuthServer
// Handles login/logout via the provider. Tokens are stored in the auth
// cookie and extracted by ITokenProvider for gRPC calls.
// -----------------------------------------------------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Events.OnValidatePrincipal = CookieTokenRefresher.ValidateOrRefreshTokenAsync;
})
.AddOpenIdConnect(options =>
{
    options.Authority = builder.Configuration["Oidc:Authority"];
    options.ClientId = builder.Configuration["Oidc:ClientId"];
    options.ClientSecret = builder.Configuration["Oidc:ClientSecret"];
    options.ResponseType = "code";
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.Scope.Add("offline_access");
    options.Scope.Add("campushub.api");

    options.CallbackPath = "/callback";
    options.ClaimsIssuer = "CampusHub";
    options.SaveTokens = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Map the provider's "name" claim onto User.Identity.Name -- without this the
        // display name comes back null and the greeting is blank.
        NameClaimType = "name",
        // The provider writes roles under a NAMESPACED claim. Without this line
        // <AuthorizeView Roles="..."> matches nothing, silently, and every menu link hides.
        RoleClaimType = "https://campushub-api/roles"
    };
});

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();

// -----------------------------------------------------------------
// Token Provider: Extracts bearer token from the auth cookie
// Used by gRPC clients to propagate tokens to the gRPC server.
// -----------------------------------------------------------------
builder.Services.AddScoped<ITokenProvider, AuthStateTokenProvider>();

// -----------------------------------------------------------------
// gRPC client helper (pre-built): adds one client and attaches the
// user's access token to every call it makes (AddCallCredentials).
// -----------------------------------------------------------------
var grpcServerUrl = builder.Configuration["GrpcServer:Url"]
    ?? "https://localhost:7001";

// Unused until the first client slot below is filled, so CI's --warnaserror
// build of the untouched starter does not fail on CS8321.
#pragma warning disable CS8321
void ConfigureGrpcClient<TClient>(IServiceCollection services)
    where TClient : class
{
    services.AddGrpcClient<TClient>(options =>
    {
        options.Address = new Uri(grpcServerUrl);
    })
    .AddCallCredentials(async (context, metadata, serviceProvider) =>
    {
        var tokenProvider = serviceProvider.GetRequiredService<ITokenProvider>();
        var token = await tokenProvider.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            metadata.Add("Authorization", $"Bearer {token}");
        }
    });
}
#pragma warning restore CS8321

// -----------------------------------------------------------------
// gRPC clients: one ConfigureGrpcClient<T>() per service.
// Write your line INSIDE your own slot only.
// -----------------------------------------------------------------
// [Course] slot: your gRPC client registration (Step 6)
ConfigureGrpcClient<CourseService.CourseServiceClient>(builder.Services);
// [Course] end of slot

// [Student Record] slot: your gRPC client registration (Step 6)
ConfigureGrpcClient<StudentRecordService.StudentRecordServiceClient>(builder.Services);
// [Student Record] end of slot

// [Library] slot: your gRPC client registration (Step 6)
ConfigureGrpcClient<LibraryService.LibraryServiceClient>(builder.Services);
// [Library] end of slot

// [Event] slot: your gRPC client registration (Step 6)
ConfigureGrpcClient<EventService.EventServiceClient>(builder.Services);
// [Event] end of slot

// [Facility] slot: your gRPC client registration (Step 6)
ConfigureGrpcClient<FacilityService.FacilityServiceClient>(builder.Services);
// [Facility] end of slot
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// -----------------------------------------------------------------
// Login/Logout Endpoints
// -----------------------------------------------------------------
app.MapGet("/login", async (HttpContext context) =>
{
    await context.ChallengeAsync(OpenIdConnectDefaults.AuthenticationScheme,
        new AuthenticationProperties { RedirectUri = "/" });
});

app.MapGet("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    await context.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
});

app.MapRazorComponents<SecureServices.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
