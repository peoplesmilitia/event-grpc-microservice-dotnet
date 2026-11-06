namespace SecureServices.GrpcServer.Entities;

public class StudentRecord
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public string CourseCode { get; set; } = "";
    public string Semester { get; set; } = "";
    public string Grade { get; set; } = "";
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrolledAt { get; set; }
}

public enum EnrollmentStatus
{
    Active = 1,
    Completed = 2,
    Withdrawn = 3
}
