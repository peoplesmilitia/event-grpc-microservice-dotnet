# AuthServer Setup Guide

The **Campus Service Hub** application signs users in with the **CampusHub AuthServer** — the same
OpenID Connect provider you used in Module 2. It runs on your own machine, it ships with the
course, and the `campushub-lab2` application is already registered inside it.

**There is nothing to sign up for and no credentials to collect.** No tenant, no dashboard, no
client ID to paste, no shared password to chase down. Start the server, set one config value, and
log in.

> **Why the course runs its own provider.** Your client code is byte-for-byte identical against
> this server, Entra, or Google — that is what implementing a standard means. What you gain
> by hosting it is that you can **read its log**, you can **break it safely**, and there are **no
> shared credentials to leak**.

---

## Contents

- [Step 1: Start the AuthServer](#step-1-start-the-authserver)
- [Step 2: Supply the client secret](#step-2-supply-the-client-secret)
- [Step 3: The two lines that break every policy check — already in the starter](#step-3-the-two-lines-that-break-every-policy-check--already-in-the-starter)
- [Step 4: Verify](#step-4-verify)
- [Sign-in accounts](#sign-in-accounts)
- [Troubleshooting](#troubleshooting)

---

## Step 1: Start the AuthServer

**Download `CampusHub-AuthServer.zip` again for Lab 2**, even if you kept your Day 12 copy: the
Lab 2 edition adds the permissions the Course, Library and Facility handlers check, and the
`campushub-lab2` registration is inside it. Check it: the sign-in page says
**AuthServer · Lab 2 edition** under the CampusHub heading.

> **Keep that folder outside this repository.** `Seed/Clients.cs` holds the client secrets for
> every registered application, so an AuthServer unzipped inside your team repo commits a client
> secret, which is flagged to your instructor beside D2. Two sibling folders, never one inside the other.

In its own terminal:

```bash
cd CampusHub-AuthServer
dotnet run --project src/CampusHub.AuthServer --urls https://localhost:7300
```

On first run it creates a small local database and seeds itself — the registered applications and
scopes scroll past. That happens once.

**Leave this window open.** The console is where the provider tells you what your application got
wrong, in the specification's own vocabulary. It is the thing a hosted provider keeps behind a
dashboard you cannot read.

Confirm it is up by opening <https://localhost:7300/.well-known/openid-configuration>. You should
get a JSON **discovery document** listing `authorization_endpoint`, `token_endpoint` and `jwks_uri`
— the file your app reads at startup so no endpoint URL is ever hardcoded.

### Your configuration is already correct

Both `appsettings.json` files in the starter are filled in and pinned. **You do not edit them:**

| Setting | Value | Where |
|---|---|---|
| `Oidc:Authority` | `https://localhost:7300/` | Web **and** gRPC server |
| `Oidc:ClientId` | `campushub-lab2` | Web |
| `Oidc:Audience` | `https://campushub-api` | Web **and** gRPC server |

The gRPC server needs no database: its data is the in-memory repositories in `Data/`.

The one value that is **not** in `appsettings.json` is the client secret. That is Step 2.

---

## Step 2: Supply the client secret

Your app has to prove to the provider that it is the real server-side application and not
something impersonating it. That proof is the **client secret**, and it does not go in a committed
file. Run this once, in the Web project's own folder:

```bash
cd src/SecureServices.Web
dotnet user-secrets set "Oidc:ClientSecret" "lab2-secret"
```

Until you do, sign-in fails with **`invalid_client`**.

> **The value is not the point — the habit is.** `lab2-secret` is fixture data: the same literal
> string is checked into the AuthServer's own `Seed/Clients.cs`, so nothing is being protected
> here and you can read it in this guide. A *real* client secret — one issued by a provider, for
> an app other people can reach — is exactly the same shape of value in exactly the same
> configuration slot, and it must never reach the repository. You met this rule on Day 13; Lab 2
> is where you keep it. **Your instructor checks it**: a credential committed to
> source is flagged to your instructor beside D2.

---

## Step 3: The two lines that break every policy check — already in the starter

The starter already configures the JWT bearer handler in `SecureServices.GrpcServer/Program.cs`,
with an explicit `TokenValidationParameters` block. **Extend it; do not replace it.** Pasting a
shorter `AddJwtBearer` block over it deletes the two lines below, and with them every policy
check:

```csharp
options.MapInboundClaims = false;                       // keeps "sub" as "sub"
options.TokenValidationParameters = new TokenValidationParameters
{
    // ...issuer, audience, lifetime and signing-key validation...
    RoleClaimType = "https://campushub-api/roles"       // where the AuthServer puts Lab 2 roles
};
```

- **`RoleClaimType`** is what makes role checks (`RequireRole`, `User.IsInRole`) work. The
  AuthServer writes Lab 2 roles under the namespaced claim `https://campushub-api/roles`, and role
  checks read `RoleClaimType`, so without this line every role check denies a perfectly valid
  token. The five Lab 2 policies check a **permission** in your handler, not a role, but keep the
  line. The Web app's `Program.cs` sets the same `RoleClaimType` for sign-in, which is what makes
  `<AuthorizeView Roles="...">` in your menu work.
- **`MapInboundClaims = false`** stops the handler renaming short claims to long Microsoft URI
  claim types. The one that matters here is `sub`: with remapping on, it arrives as
  `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier`, so any ownership check that reads `sub`
  silently fails.

Neither failure produces an error. Requests are just denied. Expect to spend 10–60 minutes of
confused debugging if either line goes missing.

The **Blazor Gotchas** reference, **Section 2.1**, has the full
explanation. It is on the course's Brightspace site under Reference Materials.

---

## Step 4: Verify

1. Start the **AuthServer** (Step 1), then `SecureServices.GrpcServer`, then `SecureServices.Web`.
   On Windows, double-click `Start-GrpcServer.cmd`, then `Start-Web.cmd`, in the repo root.
2. Browse to `https://localhost:5001` and click **Log in** — you should land on the AuthServer's
   login page.
3. Sign in as a **role user** (for example `course-admin@sdev2351.local`). You should be
   redirected back and signed in. On the untouched starter, each stream page shows a `TODO` placeholder, and each list page
   shows a "This page could not load" message until its owner registers that service's gRPC client (Step 6). The other
   pages keep working. Once yours is built, signing in with your service's role user should load its data.
4. Log out. Sign in as `no-role@sdev2351.local`. Your own service page must show the server's **permission-denied**
   error instead of data. The gRPC server enforces your policy, not the page. If the data
   appears, your authorization is not being enforced. Start with the role-check entry in
   Troubleshooting.

The last check — signing in as `no-role` — is the one that proves your security works. An app that
lets everyone in looks perfect until it is graded.

---

## Sign-in accounts

Every account uses the same password:

```
Campus#Hub2351
```

| Login | Role | Use it to test |
|-------|------|----------------|
| `course-admin@sdev2351.local` | CourseAdmin | Course service |
| `records@sdev2351.local` | RecordsAccess | StudentRecord service |
| `library-staff@sdev2351.local` | LibraryStaff | Library service |
| `event-organizer@sdev2351.local` | EventOrganizer | Event service |
| `facility-manager@sdev2351.local` | FacilityManager | Facility service |
| `multi-role@sdev2351.local` | every Lab 2 role | click through the whole app in one session |
| `no-role@sdev2351.local` | none | **confirm that protected services reject you** |

The `no-role` user is the important one: it is the only way to *see* that your authorization
actually blocks unauthorized requests, instead of just assuming it does from reading the code.

**Reset the server** with `dotnet run --project src/CampusHub.AuthServer -- --reset` — it deletes the database and reseeds. You need
it after any change to `Seed/Clients.cs`; you do **not** need it after a change to the users.

---

## Troubleshooting

### Role or permission checks silently fail against a valid login
Check `RoleClaimType = "https://campushub-api/roles"` first (role policies), then
`options.MapInboundClaims = false` (policies that read `sub`). Both live in
`GrpcServer/Program.cs`, and both are in the starter unless someone replaced the `AddJwtBearer`
block. This is the single most common Lab 2 failure, and it produces no error message. See Step 3.

### Your handler denies a user who should get in
Your handler checks a `permissions` claim, which neither line above affects. Check that the sign-in
page says **AuthServer · Lab 2 edition**: the earlier AuthServer has no `courses:manage`,
`library:manage` or `facilities:manage` permission, so it must be re-downloaded. Then check that
the permission string in your handler matches exactly (`courses:manage`, not `course:manage`).

### "Invalid audience"
The `Oidc:Audience` value must be identical in the Web app, the gRPC server, and the resource
registered in the AuthServer — all three read `https://campushub-api`. Do not change it.

### Access token is rejected with "The audience 'empty' is invalid"
Your app is not requesting the `campushub.api` scope, so the provider issues a token with no `aud`
claim. The starter already adds it — check `options.Scope.Add("campushub.api")` in the Web app's
OIDC options.

### Roles are missing from the token
The client is registered with the wrong claim profile. Lab 2's is `campushub-lab2`, which emits
roles under `https://campushub-api/roles`. If you edited `Seed/Clients.cs`, re-run with `--reset`
— registrations are persisted and an edited one is ignored until the store is rebuilt.

### `invalid_request` — *'redirect_uri' is not valid*
Your app's callback path does not match the URI registered for `campushub-lab2`
(`https://localhost:5001/callback`). Compare `Program.cs` against `Seed/Clients.cs` — the port and
any trailing slash must match exactly. **Read the provider's console**; it names the URI it
received.

### `invalid_client`
The client secret is missing or wrong — you have not run Step 2, or you ran it in the wrong
folder. `dotnet user-secrets` is per-project: it must be run inside `src/SecureServices.Web`.

### "Correlation failed" after entering credentials
Your app is running over plain HTTP. OIDC's correlation and nonce cookies are marked `Secure`, so
the browser silently drops them. Run over HTTPS — `dotnet dev-certs https --trust` if the
certificate is not trusted yet.

### Login page never appears; the app hangs at startup
The AuthServer is not running. Start it — nothing else works until it is.

### Every protected page bounces back to the login screen forever
The cookie refresh path is failing. `CookieTokenRefresher` exchanges the refresh token at the
provider's `/connect/token` endpoint; if that call fails it rejects the session and the app
redirects again. Confirm the AuthServer is still running and check its console for the failed
token request.

---

*Last updated: 2026-07-28 — replaces the old per-vendor setup guide; Lab 2 now runs against the course's own OIDC provider, so the six dashboard-provisioning steps and the create-your-own-tenant appendix are gone.*
