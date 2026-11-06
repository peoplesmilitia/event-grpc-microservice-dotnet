using SecureServices.GrpcServer.Entities;

namespace SecureServices.GrpcServer.Data;

/// <summary>
/// The course catalog, held in memory. Registered as a singleton in Program.cs, so every call
/// reads the same list. The list is read-only: no RPC in this lab changes it.
/// </summary>
public class CourseRepository
{
    public IReadOnlyList<Course> Courses { get; } =
    [
        new() { Id = 1, Code = "SDEV2351", Title = "Intermediate Enterprise Application Programming", Description = "Enterprise C# patterns with Blazor, gRPC, and EF Core.", Department = "DMIT", Credits = 3, MaxEnrollment = 36 },
        new() { Id = 2, Code = "SDEV2301", Title = "Web Application Development", Description = "Fundamentals of Blazor and web development with C#.", Department = "DMIT", Credits = 3, MaxEnrollment = 36 },
        new() { Id = 3, Code = "DMIT2028", Title = "Systems Analysis and Design", Description = "Requirements gathering and system design methodologies.", Department = "DMIT", Credits = 3, MaxEnrollment = 36 },
        new() { Id = 4, Code = "CPSC1012", Title = "Programming Fundamentals", Description = "Introduction to programming with C#.", Department = "DMIT", Credits = 4, MaxEnrollment = 40 },
        new() { Id = 5, Code = "MATH1180", Title = "Linear Algebra", Description = "Vectors, matrices, and linear transformations.", Department = "Mathematics", Credits = 3, MaxEnrollment = 40 },
        new() { Id = 6, Code = "COMM1173", Title = "Technical Communication", Description = "Professional writing for the technology industry.", Department = "Communication", Credits = 3, MaxEnrollment = 35 },
        new() { Id = 7, Code = "PHYS1150", Title = "Physics for Technology", Description = "Applied physics for engineering and technology.", Department = "Science", Credits = 3, MaxEnrollment = 40 }
    ];
}
