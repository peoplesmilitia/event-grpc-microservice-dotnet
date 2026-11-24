using Microsoft.AspNetCore.Components;
using SecureServices.Shared.Protos;

namespace SecureServices.Web.Features.Events.Pages;

public partial class EventStream
{
    [Inject]
    private EventService.EventServiceClient EventClient { get; set; } = default!;
}