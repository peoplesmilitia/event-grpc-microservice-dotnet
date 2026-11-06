using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// Custom authorization requirement for the FacilityService.
/// The requirement class is provided; the handler (in its own file, FacilityManagerHandler.cs) is a TODO stub.
///
/// Team member 5 must implement the handler logic to authorize access
/// for users who carry the "facilities:manage" permission.
/// </summary>
public class FacilityManagerRequirement : IAuthorizationRequirement { }
