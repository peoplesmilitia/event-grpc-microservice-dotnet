using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Services.Event;

namespace SecureServices.Tests.Event;

/// <summary>
/// Visible instructor tests for EventService authorization (Team member 4).
/// </summary>
public class EventAuthTests
{
    [Fact]
    public void EventGrpcService_HasAuthorizeAttribute()
    {
        // Arrange
        var serviceType = typeof(EventGrpcService);

        // Act
        var attribute = serviceType.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        Assert.NotNull(attribute);
        Assert.Equal("EventOrganizer", attribute.Policy);
    }
}
