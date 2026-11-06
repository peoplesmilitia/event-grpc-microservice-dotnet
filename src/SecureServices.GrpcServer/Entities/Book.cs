namespace SecureServices.GrpcServer.Entities;

public class Book
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public BookStatus Status { get; set; }
}

public enum BookStatus
{
    Available = 1,
    CheckedOut = 2,
    Reserved = 3
}
