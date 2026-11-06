using SecureServices.GrpcServer.Services.StudentRecord;
using SecureServices.Shared.Protos;

namespace SecureServices.Tests.StudentRecord;

/// <summary>
/// Visible instructor tests for StudentRecordService (Team member 2).
/// These tests will fail until the student implements the service.
/// </summary>
public class StudentRecordServiceTests
{
    [Fact]
    public async Task GetStudentRecord_WithValidId_ReturnsRecord()
    {
        // Arrange
        var service = new StudentRecordGrpcService(new StudentRecordRepository());
        var context = TestHelpers.CreateMockCallContext();
        var request = new GetStudentRecordRequest { Id = 1 };

        // Act
        var response = await service.GetStudentRecord(request, context);

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("user-001", response.StudentId);
        Assert.Equal("SDEV2351", response.CourseCode);
    }
}
