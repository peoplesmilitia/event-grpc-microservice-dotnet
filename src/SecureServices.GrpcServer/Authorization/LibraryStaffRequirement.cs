using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// Custom authorization requirement for the LibraryService.
/// The requirement class is provided; the handler (in its own file, LibraryStaffHandler.cs) is a TODO stub.
///
/// Team member 3 must implement the handler logic to authorize access
/// for users who carry the "library:manage" permission.
/// </summary>
public class LibraryStaffRequirement : IAuthorizationRequirement { }
