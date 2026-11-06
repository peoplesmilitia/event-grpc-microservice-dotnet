using SecureServices.GrpcServer.Entities;

namespace SecureServices.GrpcServer.Data;

/// <summary>
/// The library's books, held in memory. Registered as a singleton in Program.cs, so every call
/// reads the same list. The list is read-only: no RPC in this lab changes it.
/// </summary>
public class BookRepository
{
    public IReadOnlyList<Book> Books { get; } =
    [
        new() { Id = 1, Isbn = "978-0-13-468599-1", Title = "C# in Depth", Author = "Jon Skeet", Category = "Programming", TotalCopies = 5, AvailableCopies = 3, Status = BookStatus.Available },
        new() { Id = 2, Isbn = "978-0-13-235088-4", Title = "Clean Code", Author = "Robert C. Martin", Category = "Software Engineering", TotalCopies = 4, AvailableCopies = 0, Status = BookStatus.CheckedOut },
        new() { Id = 3, Isbn = "978-0-20-161622-4", Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Category = "Software Engineering", TotalCopies = 3, AvailableCopies = 2, Status = BookStatus.Available },
        new() { Id = 4, Isbn = "978-1-09-113674-2", Title = "ASP.NET Core in Action", Author = "Andrew Lock", Category = "Programming", TotalCopies = 6, AvailableCopies = 4, Status = BookStatus.Available },
        new() { Id = 5, Isbn = "978-0-32-112521-7", Title = "Domain-Driven Design", Author = "Eric Evans", Category = "Architecture", TotalCopies = 2, AvailableCopies = 1, Status = BookStatus.Reserved },
        new() { Id = 6, Isbn = "978-0-59-651798-4", Title = "Head First Design Patterns", Author = "Eric Freeman", Category = "Programming", TotalCopies = 4, AvailableCopies = 2, Status = BookStatus.Available },
        new() { Id = 7, Isbn = "978-0-13-468599-2", Title = "Concurrency in C# Cookbook", Author = "Stephen Cleary", Category = "Programming", TotalCopies = 3, AvailableCopies = 3, Status = BookStatus.Available }
    ];
}
