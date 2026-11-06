using SecureServices.GrpcServer.Entities;

namespace SecureServices.GrpcServer.Data;

/// <summary>
/// Campus facilities, held in memory. Registered as a singleton in Program.cs, so every call
/// reads the same list. The list is read-only: no RPC in this lab changes it.
/// </summary>
public class FacilityRepository
{
    public IReadOnlyList<Facility> Facilities { get; } =
    [
        new() { Id = 1, Name = "CAT-250 Computer Lab", Building = "CAT", RoomNumber = "250", Capacity = 36, Type = FacilityType.Lab, IsAvailable = true },
        new() { Id = 2, Name = "CAT-350 Computer Lab", Building = "CAT", RoomNumber = "350", Capacity = 36, Type = FacilityType.Lab, IsAvailable = false },
        new() { Id = 3, Name = "HP Centre Room 120", Building = "HP Centre", RoomNumber = "120", Capacity = 60, Type = FacilityType.Classroom, IsAvailable = true },
        new() { Id = 4, Name = "Library Meeting Room 3", Building = "Library", RoomNumber = "3", Capacity = 10, Type = FacilityType.MeetingRoom, IsAvailable = true },
        new() { Id = 5, Name = "Main Gym", Building = "Main", RoomNumber = "GYM", Capacity = 500, Type = FacilityType.Auditorium, IsAvailable = false },
        new() { Id = 6, Name = "CAT-150 Classroom", Building = "CAT", RoomNumber = "150", Capacity = 40, Type = FacilityType.Classroom, IsAvailable = true },
        new() { Id = 7, Name = "Tower Board Room", Building = "Tower", RoomNumber = "1201", Capacity = 20, Type = FacilityType.MeetingRoom, IsAvailable = true }
    ];
}
