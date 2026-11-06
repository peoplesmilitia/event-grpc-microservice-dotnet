using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Services.Facility;

namespace SecureServices.Tests.Facility;

/// <summary>
/// Visible instructor tests for FacilityService authorization (Team member 5).
/// </summary>
public class FacilityAuthTests
{
    [Fact]
    public void FacilityGrpcService_HasAuthorizeAttribute()
    {
        // Arrange
        var serviceType = typeof(FacilityGrpcService);

        // Act
        var attribute = serviceType.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        Assert.NotNull(attribute);
        Assert.Equal("FacilityManager", attribute.Policy);
    }
}
