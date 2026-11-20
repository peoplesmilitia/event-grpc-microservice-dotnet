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
[Authorize(Policy = "EventOrganizer")]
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
    public override Task<EventResponse> GetEvent(GetEventRequest request, ServerCallContext context)
    {
        if (request.Id <= 0)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Event with ID {request.Id} not found."));
        }

        var item = _repository.Events.FirstOrDefault(e => e.Id == request.Id);

        if (item is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Event with ID {request.Id} not found."));
        }

        return Task.FromResult(ToMessage(item));
    }

    private static EventResponse ToMessage(Entities.Event item)
    {
        return new EventResponse
        {
            Id = item.Id,
            Title = item.Title,
            Location = item.Location,
            Category = item.Category,
            Capacity = item.Capacity,
            RegisteredCount = item.RegisteredCount,
            StartsAt = item.StartsAt.ToString("O"),
            EndsAt = item.EndsAt.ToString("O")
        };
    }

    // TODO: Implement StreamEvents. Requirements: Step 5 on your service page (Lab-02-Service-Event.md).
    public override async Task StreamEvents(
        StreamEventsRequest request,
        IServerStreamWriter<EventResponse> responseStream,
        ServerCallContext context)
    {
        var events = string.IsNullOrWhiteSpace(request.Category)
            ? _repository.Events
            : _repository.Events.Where(e =>
                string.Equals(e.Category, request.Category, StringComparison.OrdinalIgnoreCase));

        foreach (var item in events)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            await responseStream.WriteAsync(ToMessage(item), context.CancellationToken);
            await Task.Delay(500, context.CancellationToken);
        }
    }
}