using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// TODO: Implement authorization logic for course access.
/// Requirements: the Handler row in Step 4 on your service page (Lab-02-Service-Course.md).
/// </summary>
public class CourseAdminHandler : AuthorizationHandler<CourseAdminRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CourseAdminRequirement requirement)
    {
        // TODO: Implement CourseAdminHandler. Requirements: Step 4 on your service page (Lab-02-Service-Course.md).
        if (context.User.Identity?.IsAuthenticated == true && 
            context.User.HasClaim("permissions", "courses:manage"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
