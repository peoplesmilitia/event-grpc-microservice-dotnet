namespace SecureServices.GrpcServer.Entities;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Department { get; set; } = "";
    public int Credits { get; set; }
    public int MaxEnrollment { get; set; }
}
