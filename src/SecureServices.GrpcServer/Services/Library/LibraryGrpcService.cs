using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Data;
using SecureServices.Shared.Protos;

namespace SecureServices.GrpcServer.Services.Library;

/// <summary>
/// Team member 3: LibraryService -- manages the campus library book catalog.
/// Authorization: custom "LibraryStaff" policy. Your handler checks the "library:manage" permission.
///
/// TODO: Override both RPC methods. Requirements: Steps 3 and 5 on your service page (Lab-02-Service-Library.md).
/// </summary>
// TODO: Add your [Authorize] policy attribute here. Requirements: Step 4 on your service page (Lab-02-Service-Library.md).
public class LibraryGrpcService : LibraryService.LibraryServiceBase
{
    private readonly BookRepository _repository;

    // Pre-built on purpose, do not change: every test creates this service with
    // new LibraryGrpcService(new BookRepository()), and all five services' tests compile as
    // one project, so a missing or changed constructor stops every team member's tests.
    public LibraryGrpcService(BookRepository repository)
    {
        _repository = repository;
    }

    // TODO: Implement GetBook. Requirements: Step 3 on your service page (Lab-02-Service-Library.md).

    // TODO: Implement StreamBooks. Requirements: Step 5 on your service page (Lab-02-Service-Library.md).
}
