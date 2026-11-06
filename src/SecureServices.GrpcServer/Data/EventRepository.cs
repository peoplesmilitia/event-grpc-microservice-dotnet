using SecureServices.GrpcServer.Entities;

namespace SecureServices.GrpcServer.Data;

/// <summary>
/// Campus events, held in memory. Registered as a singleton in Program.cs, so every call
/// reads the same list. The list is read-only: no RPC in this lab changes it.
/// </summary>
public class EventRepository
{
    public IReadOnlyList<Event> Events { get; } =
    [
        new() { Id = 1, Title = "Tech Talk: gRPC in Production", Description = "Industry speaker on gRPC best practices.", Location = "CAT-250", Category = "Technology", OrganizerId = "user-001", StartsAt = new DateTime(2026, 2, 15, 14, 0, 0), EndsAt = new DateTime(2026, 2, 15, 15, 30, 0), Capacity = 50, RegisteredCount = 32 },
        new() { Id = 2, Title = "Hackathon 2026", Description = "24-hour coding challenge. Teams of 4.", Location = "HP Centre", Category = "Competition", OrganizerId = "user-002", StartsAt = new DateTime(2026, 3, 1, 9, 0, 0), EndsAt = new DateTime(2026, 3, 2, 9, 0, 0), Capacity = 100, RegisteredCount = 76 },
        new() { Id = 3, Title = "Career Fair", Description = "Meet employers from the tech industry.", Location = "Main Gym", Category = "Career", OrganizerId = "user-003", StartsAt = new DateTime(2026, 3, 10, 10, 0, 0), EndsAt = new DateTime(2026, 3, 10, 16, 0, 0), Capacity = 200, RegisteredCount = 145 },
        new() { Id = 4, Title = "Study Group: EF Core", Description = "Weekly study group for database patterns.", Location = "Library Room 3", Category = "Academic", OrganizerId = "user-001", StartsAt = new DateTime(2026, 2, 20, 12, 0, 0), EndsAt = new DateTime(2026, 2, 20, 13, 0, 0), Capacity = 15, RegisteredCount = 8 },
        new() { Id = 5, Title = "Pizza and Code Night", Description = "Casual coding evening with free pizza.", Location = "CAT-350", Category = "Social", OrganizerId = "user-002", StartsAt = new DateTime(2026, 2, 28, 17, 0, 0), EndsAt = new DateTime(2026, 2, 28, 20, 0, 0), Capacity = 30, RegisteredCount = 25 },
        new() { Id = 6, Title = "Workshop: OIDC Setup", Description = "Hands-on workshop for OIDC configuration.", Location = "CAT-250", Category = "Technology", OrganizerId = "user-003", StartsAt = new DateTime(2026, 2, 10, 14, 0, 0), EndsAt = new DateTime(2026, 2, 10, 16, 0, 0), Capacity = 30, RegisteredCount = 28 }
    ];
}
