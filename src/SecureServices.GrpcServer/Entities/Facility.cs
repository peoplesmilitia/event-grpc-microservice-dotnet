namespace SecureServices.GrpcServer.Entities;

public class Facility
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Building { get; set; } = "";
    public string RoomNumber { get; set; } = "";
    public int Capacity { get; set; }
    public FacilityType Type { get; set; }
    public bool IsAvailable { get; set; }
}

public enum FacilityType
{
    Classroom = 1,
    Lab = 2,
    MeetingRoom = 3,
    Auditorium = 4
}
