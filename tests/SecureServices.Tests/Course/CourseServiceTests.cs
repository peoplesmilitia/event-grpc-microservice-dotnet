using SecureServices.GrpcServer.Services.Course;
using SecureServices.Shared.Protos;

namespace SecureServices.Tests.Course;

/// <summary>
/// Visible instructor tests for CourseService (Team member 1).
/// These tests will fail until the student implements the service.
/// </summary>
public class CourseServiceTests
{
    [Fact]
    public async Task GetCourse_WithValidId_ReturnsCourse()
    {
        // Arrange
        var service = new CourseGrpcService(new CourseRepository());
        var context = TestHelpers.CreateMockCallContext();
        var request = new GetCourseRequest { Id = 1 };

        // Act
        var response = await service.GetCourse(request, context);

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("SDEV2351", response.Code);
        Assert.Equal("DMIT", response.Department);
    }
}
