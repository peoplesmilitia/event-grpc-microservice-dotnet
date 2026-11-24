using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// TODO: Implement authorization logic for student record access.
/// Requirements: the Handler row in Step 4 on your service page (Lab-02-Service-Student-Record.md).
///
/// Per-record ownership ("sub" matches the requested student_id) is not checked
/// here: the policy runs before the RPC method, so the requested id is not
/// available yet. Ownership is not required for this lab.
/// </summary>
public class RecordsAccessHandler : AuthorizationHandler<RecordsAccessRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        RecordsAccessRequirement requirement)
    {
        // TODO: Implement RecordsAccessHandler. Requirements: Step 4 on your service page (Lab-02-Service-Student-Record.md).
        if(context.User.Identity?.IsAuthenticated == true && 
            context.User.HasClaim("permissions", "records:read"))
        {
            context.Succeed(requirement);
        }
        return Task.CompletedTask;
    }
}
