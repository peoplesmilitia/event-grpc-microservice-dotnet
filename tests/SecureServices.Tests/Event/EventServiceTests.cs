using SecureServices.GrpcServer.Services.Event;
using SecureServices.Shared.Protos;

namespace SecureServices.Tests.Event;

/// <summary>
/// Visible instructor tests for EventService (Team member 4).
/// These tests will fail until the student implements the service.
/// </summary>
public class EventServiceTests
{
    [Fact]
    public async Task GetEvent_WithValidId_ReturnsEvent()
    {
        // Arrange
        var service = new EventGrpcService(new EventRepository());
        var context = TestHelpers.CreateMockCallContext();
        var request = new GetEventRequest { Id = 1 };

        // Act
        var response = await service.GetEvent(request, context);

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("Tech Talk: gRPC in Production", response.Title);
        Assert.Equal("CAT-250", response.Location);
    }
}
