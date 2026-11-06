using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// Custom authorization requirement for the EventService.
/// The requirement class is provided; the handler (in its own file, EventOrganizerHandler.cs) is a TODO stub.
///
/// Team member 4 must implement the handler logic to authorize access
/// for users who carry the "events:manage" permission.
/// </summary>
public class EventOrganizerRequirement : IAuthorizationRequirement { }
