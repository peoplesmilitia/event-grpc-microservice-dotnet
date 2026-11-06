using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// Custom authorization requirement for the CourseService.
/// The requirement class is provided; the handler (in its own file, CourseAdminHandler.cs) is a TODO stub.
///
/// Team member 1 must implement the handler logic to authorize access
/// for users who carry the "courses:manage" permission.
/// </summary>
public class CourseAdminRequirement : IAuthorizationRequirement { }
