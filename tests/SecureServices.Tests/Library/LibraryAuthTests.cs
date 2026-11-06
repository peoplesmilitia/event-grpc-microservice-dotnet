using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Services.Library;

namespace SecureServices.Tests.Library;

/// <summary>
/// Visible instructor tests for LibraryService authorization (Team member 3).
/// </summary>
public class LibraryAuthTests
{
    [Fact]
    public void LibraryGrpcService_HasAuthorizeAttribute()
    {
        // Arrange
        var serviceType = typeof(LibraryGrpcService);

        // Act
        var attribute = serviceType.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        Assert.NotNull(attribute);
        Assert.Equal("LibraryStaff", attribute.Policy);
    }
}
