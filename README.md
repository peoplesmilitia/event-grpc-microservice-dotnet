# Campus Service Hub — Team My Campus Academia

<img width="235" height="193" alt="image" src="https://github.com/user-attachments/assets/67e83b48-b58f-4336-9ac9-8d484811ec6e" />

A distributed microservices solution built with .NET 10, gRPC, Blazor Server, and OpenID Connect (OIDC). Five independent vertical-slice services run behind a shared gRPC server with custom policy-based JWT authorization, consumed by a Blazor Server frontend.

## Screenshots

### OpenID Connect (OIDC) Sign-In
Authentication through the CampusHub AuthServer using the `event-organizer@sdev2351.local` role account.

<p align="center">
  <img src="screenshots/Login_OIDC.png" alt="CampusHub AuthServer OIDC Sign-In" width="800" />
</p>

### Campus Events (Unary RPC)
Blazor Server view consuming the `EventService` unary gRPC RPC to list campus events and look up events by ID.

<p align="center">
  <img src="screenshots/Events_Unary.png" alt="Campus Events Unary RPC Page" width="800" />
</p>

### Campus Events Stream *(My Contribution)*
Real-time server-streaming gRPC RPC view with category filtering and start/stop stream controls.

<p align="center">
  <img src="screenshots/Events_Stream.png" alt="Campus Events Stream Page" width="800" />
</p>

## Services
| Service | Auth Policy | Server Folder | Description |
| :--- | :--- | :--- | :--- |
| **EventService** *(My Contribution)* | Custom policy (`EventOrganizer`) | `Services/Event/` | Manages campus events (tech talks, hackathons, workshops, etc.) |
| **CourseService** | Custom policy (`CourseAdmin`) | `Services/Course/` | Manages course catalog records |
| **StudentRecordService** | Custom policy (`RecordsAccess`) | `Services/StudentRecord/` | Manages student enrollment records |
| **LibraryService** | Custom policy (`LibraryStaff`) | `Services/Library/` | Manages library book inventory |
| **FacilityService** | Custom policy (`FacilityManager`) | `Services/Facility/` | Manages campus rooms and facilities |

## My Contributions
- Implemented the **EventService** vertical slice (`Services/Event/`), including the gRPC service contract, server implementation, custom `EventOrganizer` authorization handler, and Blazor client integration.
- Wrote unit and integration tests covering authorization and RPC behavior in `tests/SecureServices.StudentTests/`.
- Collaborated using a short-lived branch-per-task workflow (`feature/`, `test/`), pull request reviews, and GitHub Actions CI.

## Team & Collaboration
Built collaboratively by **Team My Campus Academia** (team of 5) using a vertical-slice architecture, short-lived branch-per-task workflows (`feature/`, `test/`), peer pull request reviews, and GitHub Actions CI.

| Team Member | Service | Auth Policy | Server Folder | Status |
| :--- | :--- | :--- | :--- | :--- |
| **Aviral** *(Me)* | **EventService** | Custom policy (`EventOrganizer`) | `Services/Event/` | Done |
| Mark | CourseService | Custom policy (`CourseAdmin`) | `Services/Course/` | Done |
| Joao | StudentRecordService | Custom policy (`RecordsAccess`) | `Services/StudentRecord/` | Done |
| Rafi | LibraryService | Custom policy (`LibraryStaff`) | `Services/Library/` | In Progress |
| Aaron | FacilityService | Custom policy (`FacilityManager`) | `Services/Facility/` | Done |

## Architecture
Each service follows a vertical slice pattern:
- **`Protos/`** — gRPC service contracts (`.proto` files)
- **`Services/`** — gRPC server implementations
- **`Features/`** — Blazor client pages consuming each service
- **`Authorization/`** — Custom authorization handlers for policy-based access control

### Project Structure
```text
SecureServices/
  src/
    SecureServices.Shared/       # Proto files (service contracts)
    SecureServices.GrpcServer/   # gRPC server (JWT auth, in-memory repositories)
    SecureServices.Web/          # Blazor Server (cookie + OIDC, gRPC clients)
  tests/
    SecureServices.Tests/        # Integration and specification tests
    SecureServices.StudentTests/ # Unit and edge-case tests
```

## Setup

### Prerequisites
- .NET 10 SDK
- **CampusHub AuthServer** (see [AUTHSERVER-SETUP-GUIDE.md](AUTHSERVER-SETUP-GUIDE.md))

No database setup is required—each service reads from an in-memory repository in `src/SecureServices.GrpcServer/Data/` holding 35 seeded rows total:
- `CourseRepository.Courses` — 7 records
- `StudentRecordRepository.StudentRecords` — 8 records
- `BookRepository.Books` — 7 records
- `EventRepository.Events` — 6 records
- `FacilityRepository.Facilities` — 7 records

## Getting Started

1. Clone the repository and restore packages:
   ```bash
   git clone [https://github.com/peoplesmilitia/event-grpc-microservice-dotnet.git](https://github.com/peoplesmilitia/event-grpc-microservice-dotnet.git)
   dotnet restore
   ```
2. Start the CampusHub AuthServer in a separate terminal (keep the AuthServer folder outside this repository so client secrets are never committed):
   ```bash
   cd CampusHub-AuthServer
   dotnet run --project src/CampusHub.AuthServer --urls https://localhost:7300
   ```
3. Configure the client secret once per machine (replace with the matching secret configured in your AuthServer):
   ```bash
   cd src/SecureServices.Web
   dotnet user-secrets set "Oidc:ClientSecret" "<your-client-secret>"
   ```
4. Run the gRPC server:
   ```bash
   dotnet run --project src/SecureServices.GrpcServer
   ```
   *(On Windows, you can also run `Start-GrpcServer.cmd` from the repo root.)*
5. Run the Blazor web app in a separate terminal:
   ```bash
   dotnet run --project src/SecureServices.Web
   ```
   *(On Windows, you can also run `Start-Web.cmd` from the repo root.)*
6. Open `https://localhost:5001`.
   
## Running Tests
Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`). The solution includes two test projects:
- **`SecureServices.Tests`** — Integration tests organized by service namespace.
- **`SecureServices.StudentTests`** — Team-authored unit and authorization tests.

GitHub Actions CI automatically runs the full test suite on pushes to `main` and `feature/` branches, as well as on all pull requests into `main`.
