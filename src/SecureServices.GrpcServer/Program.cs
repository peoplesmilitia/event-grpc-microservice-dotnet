using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using SecureServices.GrpcServer.Authorization;
using SecureServices.GrpcServer.Data;
using SecureServices.GrpcServer.Services.Course;
using SecureServices.GrpcServer.Services.StudentRecord;
using SecureServices.GrpcServer.Services.Library;
using SecureServices.GrpcServer.Services.Event;
using SecureServices.GrpcServer.Services.Facility;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------
// Data: one in-memory repository per service (Data/*Repository.cs)
// Each holds a fixed list. Singleton, so every call reads the same
// list -- no database to install or set up.
// -----------------------------------------------------------------
builder.Services.AddSingleton<CourseRepository>();
builder.Services.AddSingleton<StudentRecordRepository>();
builder.Services.AddSingleton<BookRepository>();
builder.Services.AddSingleton<EventRepository>();
builder.Services.AddSingleton<FacilityRepository>();

// -----------------------------------------------------------------
// Authentication: JWT Bearer (validates tokens issued by the CampusHub AuthServer)
// The Web project handles OIDC login; this server validates the
// bearer tokens that the Web project forwards on gRPC calls.
// -----------------------------------------------------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Oidc:Authority"];
        options.Audience = builder.Configuration["Oidc:Audience"];
        // Keep JWT short claim names ("permissions", "name", "email") as-is — otherwise the
        // default remap to long Microsoft URI claim types breaks the claim checks in every
        // authorization handler.
        // See Shared-Resources/Reference-Materials/blazor-gotchas.md Section 2.1.
        options.MapInboundClaims = false;
        // Explicit TokenValidationParameters block: the token checks are visible in code, not left to framework defaults.
        // With Authority set, the provider hosts the signing keys at
        // {Authority}/.well-known/jwks.json so an explicit IssuerSigningKey is unnecessary;
        // ValidateIssuerSigningKey alone is enough.
        // TODO: Confirm signing key strategy with team — if the team moves to a provider that
        // does not publish a JWKS document, set IssuerSigningKey explicitly (for example a
        // SymmetricSecurityKey).
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Oidc:Authority"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Oidc:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            // The provider emits roles under a NAMESPACED claim (the AuthServer's claim profile
            // for this client writes `https://campushub-api/roles`). RequireRole reads
            // RoleClaimType, which defaults to ClaimTypes.Role — so without this line any
            // role check (`RequireRole`, `User.IsInRole`) silently fails against a perfectly
            // valid token (no error, the request is just denied). The five Lab 2 policies check
            // a permission, not a role, but keep this line so role checks keep working.
            // Point RoleClaimType at the emitted claim so role checks match.
            RoleClaimType = "https://campushub-api/roles"
        };
    });

// -----------------------------------------------------------------
// Authorization: one policy and one handler registration per service.
// AddAuthorization() is pre-built so the
// server starts while any slot below is still empty.
// Write your lines INSIDE your own slot only. The lines between the
// slots never change, so five branches merge without conflicts.
// -----------------------------------------------------------------
builder.Services.AddAuthorization();

// [Course] slot: your policy and handler registration (Step 4)
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CourseAdmin", policy =>
        policy.Requirements.Add(new CourseAdminRequirement()));

builder.Services.AddSingleton<IAuthorizationHandler, CourseAdminHandler>();
// [Course] end of slot

// [Student Record] slot: your policy and handler registration (Step 4)
builder.Services.AddAuthorizationBuilder().AddPolicy("RecordsAccess", policy =>
policy.Requirements.Add(new RecordsAccessRequirement()));

builder.Services.AddSingleton<IAuthorizationHandler, RecordsAccessHandler>();
// [Student Record] end of slot

// [Library] slot: your policy and handler registration (Step 4)
// [Library] end of slot

// [Event] slot: your policy and handler registration (Step 4)
builder.Services.Configure<AuthorizationOptions>(options =>
{
    options.AddPolicy("EventOrganizer", policy =>
        policy.Requirements.Add(new EventOrganizerRequirement()));
});
builder.Services.AddSingleton<IAuthorizationHandler, EventOrganizerHandler>();
// [Event] end of slot

// [Facility] slot: your policy and handler registration (Step 4)
builder.Services.AddAuthorizationBuilder()
	.AddPolicy("FacilityManager", policy =>
		policy.Requirements.Add(new FacilityManagerRequirement()));

builder.Services.AddSingleton<IAuthorizationHandler, FacilityManagerHandler>();
// [Facility] end of slot

// -----------------------------------------------------------------
// gRPC Services
// -----------------------------------------------------------------
builder.Services.AddGrpc();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// -----------------------------------------------------------------
// gRPC services: one MapGrpcService<T>() per service.
// Write your line INSIDE your own slot only.
// -----------------------------------------------------------------
// [Course] slot: your MapGrpcService line (Step 3)
app.MapGrpcService<CourseGrpcService>();
// [Course] end of slot

// [Student Record] slot: your MapGrpcService line (Step 3)
app.MapGrpcService<StudentRecordGrpcService>();
// [Student Record] end of slot
// [Library] slot: your MapGrpcService line (Step 3)
// [Library] end of slot

// [Event] slot: your MapGrpcService line (Step 3)
app.MapGrpcService<EventGrpcService>();
// [Event] end of slot

// [Facility] slot: your MapGrpcService line (Step 3)
app.MapGrpcService<FacilityGrpcService>();
// [Facility] end of slot
app.Run();

// Make Program class accessible for integration tests
public partial class Program { }