using Grpc.Core;
using SecureServices.GrpcServer.Data;
using SecureServices.GrpcServer.Services.Event;
using SecureServices.Shared.Protos;
using SecureServices.Tests;

namespace SecureServices.StudentTests.Event;

public class EventCaseTests
{
    [Fact]
    public async Task GetEvent_WithSeededId_ReturnsThatRow()
    {
        var repo = new EventRepository();
        var service = new EventGrpcService(repo);
        var request = new GetEventRequest { Id = 1 };

        var result = await service.GetEvent(request, TestHelpers.CreateMockCallContext());

        Assert.Equal("Tech Talk: gRPC in Production", result.Title);
    }

    [Fact]
    public async Task GetEvent_WithNonExistentId_ThrowsNotFound()
    {
        var repo = new EventRepository();
        var service = new EventGrpcService(repo);
        var request = new GetEventRequest { Id = 999 };

        var ex = await Assert.ThrowsAsync<RpcException>(() =>
            service.GetEvent(request, TestHelpers.CreateMockCallContext()));

        Assert.Equal(StatusCode.NotFound, ex.StatusCode);
    }

    [Fact]
    public async Task StreamEvents_WithNoFilter_WritesEverySeededRow()
    {
        var repo = new EventRepository();
        var service = new EventGrpcService(repo);
        var writer = new TestServerStreamWriter<EventResponse>();

        await service.StreamEvents(new StreamEventsRequest(), writer, TestHelpers.CreateMockCallContext());

        Assert.Equal(repo.Events.Count, writer.Messages.Count);
    }

    [Fact]
    public async Task StreamEvents_WithCategoryFilter_WritesOnlyMatchingRows()
    {
        var repo = new EventRepository();
        var service = new EventGrpcService(repo);
        var writer = new TestServerStreamWriter<EventResponse>();
        var request = new StreamEventsRequest { Category = "Technology" };

        await service.StreamEvents(request, writer, TestHelpers.CreateMockCallContext());

        Assert.Equal(2, writer.Messages.Count);
        Assert.Equal("Technology", writer.Messages[0].Category);
        Assert.Equal("Technology", writer.Messages[1].Category);
    }
}
