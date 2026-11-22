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
            return "You do not have permission to view upcoming events.";
        }

        return "Unable to load events at this time.";
    }

    private static string FormatDate(string rawDate)
    {
        if (DateTime.TryParse(rawDate, out var parsedDate))
        {
            return parsedDate.ToString("MMM d, yyyy h:mm tt");
        }

        return rawDate;
    }
}