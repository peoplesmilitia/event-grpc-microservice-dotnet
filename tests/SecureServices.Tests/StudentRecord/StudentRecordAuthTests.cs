using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Services.StudentRecord;

namespace SecureServices.Tests.StudentRecord;

/// <summary>
/// Visible instructor tests for StudentRecordService authorization (Team member 2).
/// Verifies the [Authorize] attribute is present with the correct policy.
/// </summary>
public class StudentRecordAuthTests
{
    [Fact]
    public void StudentRecordGrpcService_HasAuthorizeAttribute()
    {
        // Arrange
        var serviceType = typeof(StudentRecordGrpcService);

        // Act
        var attribute = serviceType.GetCustomAttribute<AuthorizeAttribute>();

        // Assert
        Assert.NotNull(attribute);
        Assert.Equal("RecordsAccess", attribute.Policy);
    }
}
