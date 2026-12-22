# AuthServer Setup Guide

The **Campus Service Hub** application signs users in with the **CampusHub AuthServer** — a local OpenID Connect provider with the `campushub-lab2` client registration preconfigured.

## Contents

* [Step 1: Start the AuthServer](#step-1-start-the-authserver)
* [Step 2: Supply the client secret](#step-2-supply-the-client-secret)
* [Step 3: Token validation configuration](#step-3-token-validation-configuration)
* [Step 4: Verify](#step-4-verify)
* [Sign-in accounts](#sign-in-accounts)
* [Troubleshooting](#troubleshooting)

## Step 1: Start the AuthServer

Keep the `CampusHub-AuthServer` folder **outside** this repository so `Seed/Clients.cs` (which holds fixture client secrets) is never committed.

In its own terminal:

```bash
cd CampusHub-AuthServer
dotnet run --project src/CampusHub.AuthServer --urls https://localhost:7300
```

On first run, it creates a local database and seeds the registered applications and scopes. Keep this terminal open to inspect provider logs and token diagnostics.

Confirm it is running by opening <https://localhost:7300/.well-known/openid-configuration>. You should see a JSON discovery document listing `authorization_endpoint`, `token_endpoint`, and `jwks_uri`.

### Preconfigured Settings

Both `appsettings.json` files are already configured:

| Setting | Value | Where |
| :--- | :--- | :--- |
| `Oidc:Authority` | `https://localhost:7300/` | Web **and** gRPC server |
| `Oidc:ClientId` | `campushub-lab2` | Web |
| `Oidc:Audience` | `https://campushub-api` | Web **and** gRPC server |

The gRPC server requires no database setup—its data lives in the in-memory repositories under `Data/`.

## Step 2: Supply the client secret

Configure the client secret using .NET User Secrets inside the Web project directory (once per machine):

```bash
cd src/SecureServices.Web
dotnet user-secrets set "Oidc:ClientSecret" "lab2-secret"
```

Without this value, sign-in fails with `invalid_client`.

## Step 3: Token validation configuration

`SecureServices.GrpcServer/Program.cs` configures JWT bearer authentication with an explicit `TokenValidationParameters` block. Keep these two lines intact when extending it:

```csharp
options.MapInboundClaims = false;
options.TokenValidationParameters = new TokenValidationParameters
{
    RoleClaimType = "https://campushub-api/roles"
};
```

* **`RoleClaimType`** — Maps role checks (`RequireRole`, `User.IsInRole`) to the `https://campushub-api/roles` claim emitted by the AuthServer. The Web app's `Program.cs` uses the same `RoleClaimType` so `<AuthorizeView Roles="...">` works as expected.
* **`MapInboundClaims = false`** — Prevents remapping short claim names (such as `sub`) to long Microsoft URI claim types, keeping ownership and identity checks consistent.

## Step 4: Verify

1. Start the **AuthServer** (Step 1), then `SecureServices.GrpcServer`, then `SecureServices.Web`.
   *(On Windows, you can double-click `Start-GrpcServer.cmd` and `Start-Web.cmd` in the repo root.)*
2. Browse to `https://localhost:5001` and click **Log in**.
3. Sign in with a role account (for example, `event-organizer@sdev2351.local`) and confirm the corresponding service data loads.
4. Log out and sign in as `no-role@sdev2351.local`. Confirm that protected service pages return a permission-denied error enforced by the gRPC server.

## Sign-in accounts

All fixture accounts use the password:

```text
Campus#Hub2351
```

| Login | Role | Use it to test |
| :--- | :--- | :--- |
| `course-admin@sdev2351.local` | `CourseAdmin` | Course service |
| `records@sdev2351.local` | `RecordsAccess` | StudentRecord service |
| `library-staff@sdev2351.local` | `LibraryStaff` | Library service |
| `event-organizer@sdev2351.local` | `EventOrganizer` | Event service |
| `facility-manager@sdev2351.local` | `FacilityManager` | Facility service |
| `multi-role@sdev2351.local` | All roles | Full app access in one session |
| `no-role@sdev2351.local` | None | Confirm protected services reject unauthorized access |

To reset and reseed the AuthServer database (required after changing `Seed/Clients.cs`):

```bash
dotnet run --project src/CampusHub.AuthServer -- --reset
```

## Troubleshooting

### Role or permission checks silently fail against a valid login
Verify `RoleClaimType = "https://campushub-api/roles"` and `options.MapInboundClaims = false` in `GrpcServer/Program.cs`.

### Handler denies a user who should have access
Verify the exact permission string in the authorization handler (for example, `courses:manage`, not `course:manage`).

### "Invalid audience"
Ensure `O
