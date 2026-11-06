using Grpc.Core;
using Grpc.Core.Testing;

namespace SecureServices.Tests;

/// <summary>
/// Shared test helper for creating a mock gRPC context. Services take their repository
/// directly: new CourseGrpcService(new CourseRepository()).
/// All test files use these helpers for consistency.
/// </summary>
public static class TestHelpers
{
    /// <summary>
    /// Creates a mock ServerCallContext for testing gRPC service methods.
    /// </summary>
    public static ServerCallContext CreateMockCallContext(
        CancellationToken cancellationToken = default)
    {
        return TestServerCallContext.Create(
            method: "TestMethod",
            host: "localhost",
            deadline: DateTime.UtcNow.AddMinutes(5),
            requestHeaders: new Metadata(),
            cancellationToken: cancellationToken,
            peer: "127.0.0.1",
            authContext: null,
            contextPropagationToken: null,
            writeHeadersFunc: (metadata) => Task.CompletedTask,
            writeOptionsGetter: () => new WriteOptions(),
            writeOptionsSetter: (writeOptions) => { });
    }
}
