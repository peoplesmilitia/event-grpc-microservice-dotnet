using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Data;
using SecureServices.GrpcServer.Entities;
using SecureServices.Shared.Protos;

namespace SecureServices.GrpcServer.Services.Library;

/// <summary>
/// Team member 3: LibraryService -- manages the campus library book catalog.
/// Authorization: custom "LibraryStaff" policy. Your handler checks the "library:manage" permission.
///
/// TODO: Override both RPC methods. Requirements: Steps 3 and 5 on your service page (Lab-02-Service-Library.md).
/// </summary>
// TODO: Add your [Authorize] policy attribute here. Requirements: Step 4 on your service page (Lab-02-Service-Library.md).
[Authorize(Policy = "LibraryStaff")]
public class LibraryGrpcService : LibraryService.LibraryServiceBase
{
    private readonly BookRepository _repository;

    // Pre-built on purpose, do not change: every test creates this service with
    // new LibraryGrpcService(new BookRepository()), and all five services' tests compile as
    // one project, so a missing or changed constructor stops every team member's tests.
    public LibraryGrpcService(BookRepository repository)
    {
        _repository = repository;
    }

    // TODO: Implement GetBook. Requirements: Step 3 on your service page (Lab-02-Service-Library.md).
    public override Task<BookResponse> GetBook(GetBookRequest request, ServerCallContext context)
    {
        var book = _repository.Books.FirstOrDefault(b => b.Id == request.Id);
        if (book == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Book with ID {request.Id} was not found."));
        }
        return Task.FromResult(ToMessage(book));
    }

    private BookResponse ToMessage(Entities.Book book)
    {
        return new BookResponse
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Author = book.Author,
            Category = book.Category,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,

            Status = book.Status switch
            {
                Entities.BookStatus.Available => Shared.Protos.BookStatus.Available,

                Entities.BookStatus.CheckedOut => Shared.Protos.BookStatus.CheckedOut,

                Entities.BookStatus.Reserved => Shared.Protos.BookStatus.Reserved,

                _ => Shared.Protos.BookStatus.Unspecified
            }
        };
    }

    // TODO: Implement StreamBooks. Requirements: Step 5 on your service page (Lab-02-Service-Library.md).
    public override async Task StreamBooks(StreamBooksRequest request, IServerStreamWriter<BookResponse> responseStream, ServerCallContext context)
    {
        var books = _repository.Books.AsEnumerable();
        if (!string.IsNullOrEmpty(request.Category))
        {
            books = books.Where(b => b.Category == request.Category);
        }

        foreach (var book in books)
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            await responseStream.WriteAsync(ToMessage(book));
            await Task.Delay(200, context.CancellationToken);
        }
    }

}