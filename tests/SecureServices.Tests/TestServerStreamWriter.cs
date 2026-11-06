using Grpc.Core;

namespace SecureServices.Tests;

/// <summary>
/// Pre-built: an in-memory stream writer for testing a server-streaming RPC. Pass it to your
/// stream method in place of the real response stream, then check <see cref="Messages"/>.
/// <code>
/// var writer = new TestServerStreamWriter&lt;Product&gt;();
/// await service.StreamProducts(new StreamProductsRequest(), writer, TestHelpers.CreateMockCallContext());
/// Assert.Equal(repository.Products.Count, writer.Messages.Count);
/// </code>
/// A stream that never ends stops at <see cref="MaxMessages"/> with an error, so a test of it
/// fails instead of running forever.
/// </summary>
public class TestServerStreamWriter<T> : IServerStreamWriter<T>
{
    /// <summary>Far more than any repository holds.</summary>
    public const int MaxMessages = 100;

    /// <summary>Every message the stream wrote, in order.</summary>
    public List<T> Messages { get; } = [];

    public WriteOptions? WriteOptions { get; set; }

    public Task WriteAsync(T message)
    {
        if (Messages.Count >= MaxMessages)
            throw new InvalidOperationException(
                $"The stream wrote more than {MaxMessages} messages without ending. Write each item once, then return.");
        Messages.Add(message);
        return Task.CompletedTask;
    }

    /// <summary>
    /// The overload your stream calls if it writes <c>WriteAsync(item, context.CancellationToken)</c>.
    /// A cancelled token ends the write with OperationCanceledException, as the real stream does.
    /// </summary>
    public Task WriteAsync(T message, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return WriteAsync(message);
    }
}
