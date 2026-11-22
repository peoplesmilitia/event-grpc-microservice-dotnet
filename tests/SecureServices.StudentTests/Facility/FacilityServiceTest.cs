using Grpc.Core;
using Grpc.Core.Testing;
using SecureServices.GrpcServer.Data;
using SecureServices.GrpcServer.Services.Facility;
using SecureServices.Shared.Protos;

namespace SecureServices.StudentTests.Facility
{
	public class FacilityServiceTest 
	{
		private static FacilityGrpcService CreateService() =>
			new FacilityGrpcService(new FacilityRepository());

		private static ServerCallContext CreateContext() =>
			TestServerCallContext.Create();

		[Fact]
		public async Task GetFacility_WithSeededId_ReturnsThatRow()
		{
			var service = CreateService();
			var response = await service.GetFacility(new GetFacilityRequest { Id = 1 }, CreateContext());

			Assert.Equal(1, response.Id);
			Assert.Equal("CAT-350 Computer Lab", response.Name);
			Assert.Equal("CAT", response.Building);
			Assert.Equal("350", response.RoomNumber);
			Assert.Equal(36, response.Capacity);
			Assert.Equal(FacilityType.Lab, response.Type);
			Assert.False(response.IsAvailable);
		}
		
		[Fact]
		public async Task GetFacility_WithoutNonExistientId_ThrowsNotFound()
		{
			var service = CreateService();
			var ex = await Assert.ThrowsAsync<RpcException>(async () =>
				await service.GetFacility(new GetFacilityRequest { Id = 999 }, CreateContext()));

			Assert.Equal(StatusCode.NotFound, ex.StatusCode);
		}
	}
}
