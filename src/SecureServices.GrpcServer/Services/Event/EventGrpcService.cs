using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Data;
using SecureServices.Shared.Protos;

namespace SecureServices.GrpcServer.Services.Event;

/// <summary>
/// Team member 4: EventService -- manages campus events and registrations.
/// Authorization: Custom "EventOrganizer" policy (handler in Authorization/EventOrganizerHandler.cs).
///
/// TODO: Override both RPC methods. Requirements: Steps 3 and 5 on your service page (Lab-02-Service-Event.md).
/// </summary>
// TODO: Add your [Authorize] policy attribute here. Requirements: Step 4 on your service page (Lab-02-Service-Event.md).
public class EventGrpcService : EventService.EventServiceBase
{
    private readonly EventRepository _repository;

    // Pre-built on purpose, do not change: every test creates this service with
    // new EventGrpcService(new EventRepository()), and all five services' tests compile as
    // one project, so a missing or changed constructor stops every team member's tests.
    public EventGrpcService(EventRepository repository)
    {
        _repository = repository;
    }

    // TODO: Implement GetEvent. Requirements: Step 3 on your service page (Lab-02-Service-Event.md).

    // TODO: Implement StreamEvents. Requirements: Step 5 on your service page (Lab-02-Service-Event.md).
}
