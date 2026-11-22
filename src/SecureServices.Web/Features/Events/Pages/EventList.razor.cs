using Grpc.Core;
using Microsoft.AspNetCore.Components;
using SecureServices.Shared.Protos;

namespace SecureServices.Web.Features.Events.Pages;

public partial class EventList
{
    [Inject]
    private EventService.EventServiceClient EventClient { get; set; } = default!;

    internal static string GetErrorMessage(RpcException ex)
    {
        if (ex.StatusCode == StatusCode.Unauthenticated)
        {
            return "You are not signed in, or your sign-in has expired.";
        }

        if (ex.StatusCode == StatusCode.PermissionDenied)
        {
            return "You do not have access to events.";
        }

        return ex.Status.Detail;
    }
}