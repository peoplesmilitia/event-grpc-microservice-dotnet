using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// TODO: Implement authorization logic for event management.
/// Requirements: the Handler row in Step 4 on your service page (Lab-02-Service-Event.md).
///
/// Per-event ownership ("sub" matches the event's organizer_id) is not checked
/// here: the policy runs before the RPC method, so the requested event is not
/// available yet. Ownership is not required for this lab.
/// </summary>
public class EventOrganizerHandler : AuthorizationHandler<EventOrganizerRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        EventOrganizerRequirement requirement)
    {
        // TODO: Implement EventOrganizerHandler. Requirements: Step 4 on your service page (Lab-02-Service-Event.md).
        if (context.User.Identity?.IsAuthenticated == true &&
            context.User.HasClaim("permissions", "events:manage"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}