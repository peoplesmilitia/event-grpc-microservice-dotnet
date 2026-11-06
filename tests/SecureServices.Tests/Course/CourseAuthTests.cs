using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Services.Course;

namespace SecureServices.Tests.Course;

/// <summary>
/// Visible instructor tests for CourseService authorization (Team member 1).
/// Verifies the [Authorize] attribute is present with the correct policy.
/// </summary>
public class CourseAuthTests
{
    [Fact]
    public void CourseGrpcService_HasAuthorizeAttribute()
    {
        // Arrange
        var serviceType = typeof(CourseGrpcService);

        // Act
        var attribute = serviceType.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        Assert.NotNull(attribute);
        Assert.Equal("CourseAdmin", attribute.Policy);
    }
}
