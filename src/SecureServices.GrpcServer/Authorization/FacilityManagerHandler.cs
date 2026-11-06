using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// TODO: Implement authorization logic for facility access.
/// Requirements: the Handler row in Step 4 on your service page (Lab-02-Service-Facility.md).
/// </summary>
public class FacilityManagerHandler : AuthorizationHandler<FacilityManagerRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        FacilityManagerRequirement requirement)
    {
        // TODO: Implement FacilityManagerHandler. Requirements: Step 4 on your service page (Lab-02-Service-Facility.md).

        return Task.CompletedTask;
    }
}
