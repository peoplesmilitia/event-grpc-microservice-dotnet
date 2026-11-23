using Microsoft.AspNetCore.Authorization;

namespace SecureServices.GrpcServer.Authorization;

/// <summary>
/// Custom authorization requirement for the StudentRecordService.
/// The requirement class is provided; the handler (in its own file, RecordsAccessHandler.cs) is a TODO stub.
///
/// Team member 2 must implement the handler logic to authorize access
/// for users who carry the "records:read" permission.
/// </summary>
public class RecordsAccessRequirement : IAuthorizationRequirement 
{
    public string Record { get; }

    public RecordsAccessRequirement(string record)
    {
        Record = record;
    }
}
