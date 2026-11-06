using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// TODO: Implement authorization logic for library access.
/// Requirements: the Handler row in Step 4 on your service page (Lab-02-Service-Library.md).
/// </summary>
public class LibraryStaffHandler : AuthorizationHandler<LibraryStaffRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        LibraryStaffRequirement requirement)
    {
        // TODO: Implement LibraryStaffHandler. Requirements: Step 4 on your service page (Lab-02-Service-Library.md).

        return Task.CompletedTask;
    }
}
