using SecureServices.GrpcServer.Services.Facility;
using SecureServices.Shared.Protos;

namespace SecureServices.Tests.Facility;

/// <summary>
/// Visible instructor tests for FacilityService (Team member 5).
/// These tests will fail until the student implements the service.
/// </summary>
public class FacilityServiceTests
{
    [Fact]
    public async Task GetFacility_WithValidId_ReturnsFacility()
    {
        // Arrange
        var service = new FacilityGrpcService(new FacilityRepository());
        var context = TestHelpers.CreateMockCallContext();
        var request = new GetFacilityRequest { Id = 1 };

        // Act
        var response = await service.GetFacility(request, context);

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("CAT-250 Computer Lab", response.Name);
        Assert.Equal("CAT", response.Building);
    }
}
