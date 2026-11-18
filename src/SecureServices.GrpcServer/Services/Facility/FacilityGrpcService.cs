using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Data;
using SecureServices.Shared.Protos;
using System.Runtime.CompilerServices;

namespace SecureServices.GrpcServer.Services.Facility;

/// <summary>
/// Team member 5: FacilityService -- manages campus room bookings and facilities.
/// Authorization: custom "FacilityManager" policy. Your handler checks the "facilities:manage" permission.
///
/// TODO: Override both RPC methods. Requirements: Steps 3 and 5 on your service page (Lab-02-Service-Facility.md).
/// </summary>
// TODO: Add your [Authorize] policy attribute here. Requirements: Step 4 on your service page (Lab-02-Service-Facility.md).
[Authorize(Policy = "FacilityManager")]
public class FacilityGrpcService : FacilityService.FacilityServiceBase
{
    private readonly FacilityRepository _repository;

    // Pre-built on purpose, do not change: every test creates this service with
    // new FacilityGrpcService(new FacilityRepository()), and all five services' tests compile as
    // one project, so a missing or changed constructor stops every team member's tests.
    public FacilityGrpcService(FacilityRepository repository)
    {
        _repository = repository;
    }

    // TODO: Implement GetFacility. Requirements: Step 3 on your service page (Lab-02-Service-Facility.md).
    public override Task<FacilityResponse> GetFacility(GetFacilityRequest request, ServerCallContext context)
    {
        var facility = _repository.Facilities.FirstOrDefault(f => f.Id == request.Id);
        if (facility == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Facility with ID {request.Id} not found."));
        }
        return Task.FromResult(ToMessage(facility));

    }
    private static FacilityResponse ToMessage(Entities.Facility f) => new FacilityResponse
    {
		Id = f.Id,
		Name = f.Name,
		Building = f.Building,
		RoomNumber = f.RoomNumber,
		Capacity = f.Capacity,
		Type = f.Type switch
        {
            Entities.FacilityType.Classroom => FacilityType.Classroom,
			Entities.FacilityType.Lab => FacilityType.Lab,
			Entities.FacilityType.MeetingRoom => FacilityType.MeetingRoom,
			Entities.FacilityType.Auditorium => FacilityType.Auditorium,
            _ => FacilityType.Unspecified
		},
        IsAvailable = f.IsAvailable
    };

    // TODO: Implement StreamFacilities. Requirements: Step 5 on your service page (Lab-02-Service-Facility.md).
    public override async Task StreamFacilities(StreamFacilitiesRequest request, IServerStreamWriter<FacilityResponse> responseStream, ServerCallContext context)
    {
        var facilities = _repository.Facilities
        .Where(f => string.IsNullOrEmpty(request.Building) || f.Building.Contains(request.Building))
        .ToList();
        
        try {
            for (int i = 0; i < facilities.Count; i++)
			{
				var facility = facilities[i];
				await responseStream.WriteAsync(ToMessage(facility));
				if (i < facilities.Count - 1)
				{
					await Task.Delay(1000, context.CancellationToken);
				}
			}
		}
        catch (OperationCanceledException) {

        }
	}
}
