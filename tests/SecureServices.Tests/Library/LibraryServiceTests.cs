using SecureServices.GrpcServer.Services.Library;
using SecureServices.Shared.Protos;

namespace SecureServices.Tests.Library;

/// <summary>
/// Visible instructor tests for LibraryService (Team member 3).
/// These tests will fail until the student implements the service.
/// </summary>
public class LibraryServiceTests
{
    [Fact]
    public async Task GetBook_WithValidId_ReturnsBook()
    {
        // Arrange
        var service = new LibraryGrpcService(new BookRepository());
        var context = TestHelpers.CreateMockCallContext();
        var request = new GetBookRequest { Id = 1 };

        // Act
        var response = await service.GetBook(request, context);

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("C# in Depth", response.Title);
        Assert.Equal("Jon Skeet", response.Author);
    }
}
