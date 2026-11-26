using Grpc.Core;
using Grpc.Core.Testing;
using SecureServices.GrpcServer.Data;
using SecureServices.GrpcServer.Services.Facility;
using SecureServices.Shared.Protos;
using SecureServices.Tests;

namespace SecureServices.StudentTests.Facility
{
	public class FacilityServiceTest 
	{
		private static FacilityGrpcService CreateService() =>
			new FacilityGrpcService(new FacilityRepository());

		private static ServerCallContext CreateContext() =>
		TestServerCallContext.Create(
			method: "test",
			host: "localhost",
			deadline: DateTime.UtcNow.AddMinutes(1),
			requestHeaders: new Metadata(),
			cancellationToken: CancellationToken.None,
			peer: "127.0.0.1",
			authContext: null,
			contextPropagationToken: null,
			writeHeadersFunc: _ => Task.CompletedTask,
			writeOptionsGetter: () => new WriteOptions(),
			writeOptionsSetter: _ => { });

		[Fact]
		public async Task GetFacility_WithSeededId_ReturnsThatRow()
		{
			var service = CreateService();
			var response = await service.GetFacility(new GetFacilityRequest { Id = 1 }, CreateContext());

			Assert.Equal(1, response.Id);
			Assert.Equal("CAT-250 Computer Lab", response.Name);
			Assert.Equal("CAT", response.Building);
			Assert.Equal("250", response.RoomNumber);
			Assert.Equal(36, response.Capacity);
			Assert.Equal(FacilityType.Lab, response.Type);
			Assert.True(response.IsAvailable);
		}
		
		[Fact]
		public async Task GetFacility_WithoutNonExistientId_ThrowsNotFound()
		{
			var service = CreateService();
			var ex = await Assert.ThrowsAsync<RpcException>(async () =>
				await service.GetFacility(new GetFacilityRequest { Id = 999 }, CreateContext()));

			Assert.Equal(StatusCode.NotFound, ex.StatusCode);
		}

		[Fact]
		public async Task StreamFacilities_WithNoFilter_WritesEverySeededRow()
		{
			var service = CreateService();
			var writer = new TestServerStreamWriter<FacilityResponse>();
			var expected = new FacilityRepository().Facilities.Count;
			await service.StreamFacilities(new StreamFacilitiesRequest(), writer, CreateContext());

			Assert.Equal(expected, writer.Messages.Count);
		}

		[Fact]
		public async Task StreamFacilities_WithBuildingFilter_WritesOnlyMatchingRows()
		{
			var service = CreateService();
			var writer = new TestServerStreamWriter<FacilityResponse>();

			await service.StreamFacilities(new StreamFacilitiesRequest { Building = "CAT" }, writer, CreateContext());

			Assert.Equal(3, writer.Messages.Count);
			Assert.All(writer.Messages, m => Assert.Equal("CAT", m.Building));
		}
	}
}
