# Campus Service Hub — Team My Campus Academia

<img width="235" height="193" alt="image" src="https://github.com/user-attachments/assets/67e83b48-b58f-4336-9ac9-8d484811ec6e" />


> **Everything you need for this lab is in Brightspace.**
>
> This repo is your team's working copy — the code, not the assignment. The full
> instructions, the rubric you'll be marked against, the submission dropbox, and the
> peer-evaluation form are all in Brightspace under **Assessments → Lab 2 — Team Secure Services**.
>
> There are no links here on purpose. Brightspace gives every section its own addresses,
> so a link saved in this repo would be wrong for most classes. Navigate from your own
> course.

## Setup

### Prerequisites
- .NET 10 SDK
- CampusHub AuthServer -- see [AUTHSERVER-SETUP-GUIDE.md](AUTHSERVER-SETUP-GUIDE.md)

No database to install. Each service reads a fixed in-memory list from a repository
in `src/SecureServices.GrpcServer/Data/` (for example `CourseRepository.cs`).

### Getting Started

1. Clone: `git clone <repo-url>`
2. Restore: `dotnet restore`
3. Start the CampusHub AuthServer (leave it running in its own terminal). **Download it again
   for Lab 2**, even if you kept your Day 12 copy: the Lab 2 edition adds the permissions the
   handlers check. Check it: the sign-in page says **AuthServer · Lab 2 edition**.
   ```bash
   cd CampusHub-AuthServer
   dotnet run --project src/CampusHub.AuthServer --urls https://localhost:7300
   ```
   The `campushub-lab2` registration ships inside it. See
   [AUTHSERVER-SETUP-GUIDE.md](AUTHSERVER-SETUP-GUIDE.md).

   > **Keep the AuthServer folder OUTSIDE the repository you just cloned.** Its
   > `Seed/Clients.cs` holds the client secrets for every registered application, so unzipping it
   > inside your team repo commits a client secret — which is flagged to your instructor beside D2. Two sibling folders, never one inside the other.
4. Supply the client secret (once per machine):
   ```bash
   cd src/SecureServices.Web
   dotnet user-secrets set "Oidc:ClientSecret" "lab2-secret"
   ```
5. Run the gRPC server:
   ```bash
   dotnet run --project src/SecureServices.GrpcServer
   ```
   On Windows you can double-click `Start-GrpcServer.cmd` in the repo root instead.
   There is no database step. The server's data lives in the five repositories in
   `Data/`, the same rows every time the server starts.
6. Run the Blazor web app (in a separate terminal):
   ```bash
   dotnet run --project src/SecureServices.Web
   ```
   On Windows you can double-click `Start-Web.cmd` in the repo root instead. It checks the client secret and opens the browser.
7. Open: https://localhost:5001

## Running Tests

Use **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`). It shows two
test projects:

- `SecureServices.Tests` -- the instructor tests you can see, one folder per service. They count toward
  rubric row A3; hidden tests you cannot run score row A1. Do not edit them. To run only the tests for your service, right-click your service's
  namespace (for example `SecureServices.Tests.Course`) and choose **Run**.
- `SecureServices.StudentTests` -- the tests you write.

Debugging a failing test is the fastest way to understand what it expects: set a breakpoint in
your service method, then right-click the test and choose **Debug**.

### What CI is telling you

Every push to `main` or a `feature/` branch, and every pull request into `main`, runs these same tests on GitHub, under the **Actions** tab. A `test/` branch is tested once you open its pull request.

**Your repo will be red until you finish the lab. That is expected — the starter is not
broken.** The instructor tests in `tests/SecureServices.Tests/` describe the *finished* behaviour, so
they fail until the code behind them exists. A few may pass from your very first commit;
those cover code you were given, not code you wrote.

Turning those tests green **is** the assignment. Watch the failure count fall as you land
features — it is the most honest progress bar you have, and green means done.

Two things follow from that:

- **Do not expect green checks on a pull request.** They will be red for most of the lab.
  Review each other's work on what the code does, not on the checkmark.
- **Never edit `tests/SecureServices.Tests/` to make CI pass.** You are marked against those tests as
  they shipped, so a weakened copy changes nothing except your grade. Your own tests belong
  in `tests/SecureServices.StudentTests/`, and writing them well is worth marks.


## Team Members

| Student | Service | Auth Type | Server folder |
|---------|---------|-----------|---------------|
| Mark | CourseService | Custom policy (CourseAdmin) | `Services/Course/` |
| Joao | StudentRecordService | Custom policy (RecordsAccess) | `Services/StudentRecord/` |
| Rafi | LibraryService | Custom policy (LibraryStaff) | `Services/Library/` |
| Aviral | EventService | Custom policy (EventOrganizer) | `Services/Event/` |
| Aaron | FacilityService | Custom policy (FacilityManager) | `Services/Facility/` |

Each service folder also holds a `README.md` for your architecture notes, for example
`src/SecureServices.GrpcServer/Services/Course/README.md`. It is written by that service's owner
alone, and nobody else edits it. Your service page, Step 11, explains the four headings.

Your service is yours for the whole lab. Your **branches are not**: make one short branch per task (`feature/course-get-rpc`, `test/course-rpcs`), merge it through a pull request, delete it, and branch again from an updated `main`. See *YOUR-FIRST-PR.md*, Step 2.

## AuthServer Configuration

[Document how a new developer runs the AuthServer and which fixture accounts exercise each role]

## Architecture

### Project Structure

```
SecureServices/
  src/
    SecureServices.Shared/       <-- Proto files (service contracts)
    SecureServices.GrpcServer/   <-- gRPC server (JWT, in-memory repositories)
    SecureServices.Web/          <-- Blazor Server (cookie + OIDC, gRPC clients)
  tests/
    SecureServices.Tests/        <-- Instructor tests (visible)
    SecureServices.StudentTests/ <-- Your tests
```

### Services

| Service | Owner | Auth Policy | Status |
|---------|-------|-------------|--------|
| CourseService | Mark | Custom policy (CourseAdmin) | DONE |
| StudentRecordService | Joao | Custom policy (RecordsAccess) | DONE |
| LibraryService | Rafi | Custom policy (LibraryStaff) | TODO |
| EventService | Aviral | Custom policy (EventOrganizer) | DONE |
| FacilityService | Aaron | Custom policy (FacilityManager) | DONE |

### Data

The five repositories in `Data/` hold 35 rows between them:

| Repository list | Records | Description |
|-------|---------|-------------|
| `CourseRepository.Courses` | 7 | SDEV2351, SDEV2301, DMIT2028, CPSC1012, MATH1180, COMM1173, PHYS1150 |
| `StudentRecordRepository.StudentRecords` | 8 | Enrollments for user-001, user-002, user-003 |
| `BookRepository.Books` | 7 | C# in Depth, Clean Code, Pragmatic Programmer, and more |
| `EventRepository.Events` | 6 | Tech talk, hackathon, career fair, study group, pizza night, workshop |
| `FacilityRepository.Facilities` | 7 | Labs, classrooms, meeting rooms, auditorium |

Each service follows the **vertical slice** pattern:
- `Protos/` -- gRPC service contract (.proto file)
- `Services/` -- gRPC server implementation
- `Features/` -- Blazor client pages consuming the service
- `Authorization/` -- Custom auth handlers (for custom policy services)

## Design Decisions

[Document your architecture and design decisions here]

## Stretch Goals

[List any optional features implemented]
