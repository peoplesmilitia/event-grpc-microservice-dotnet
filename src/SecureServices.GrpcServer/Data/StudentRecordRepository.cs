using SecureServices.GrpcServer.Entities;

namespace SecureServices.GrpcServer.Data;

/// <summary>
/// Student enrollment records, held in memory. Registered as a singleton in Program.cs, so every call
/// reads the same list. The list is read-only: no RPC in this lab changes it.
/// </summary>
public class StudentRecordRepository
{
    public IReadOnlyList<StudentRecord> StudentRecords { get; } =
    [
        new() { Id = 1, StudentId = "user-001", CourseCode = "SDEV2351", Semester = "2026-Winter", Grade = "", Status = EnrollmentStatus.Active, EnrolledAt = new DateTime(2026, 1, 6) },
        new() { Id = 2, StudentId = "user-001", CourseCode = "DMIT2028", Semester = "2026-Winter", Grade = "", Status = EnrollmentStatus.Active, EnrolledAt = new DateTime(2026, 1, 6) },
        new() { Id = 3, StudentId = "user-002", CourseCode = "SDEV2351", Semester = "2026-Winter", Grade = "", Status = EnrollmentStatus.Active, EnrolledAt = new DateTime(2026, 1, 6) },
        new() { Id = 4, StudentId = "user-002", CourseCode = "CPSC1012", Semester = "2025-Fall", Grade = "A", Status = EnrollmentStatus.Completed, EnrolledAt = new DateTime(2025, 9, 2) },
        new() { Id = 5, StudentId = "user-003", CourseCode = "MATH1180", Semester = "2025-Fall", Grade = "B+", Status = EnrollmentStatus.Completed, EnrolledAt = new DateTime(2025, 9, 2) },
        new() { Id = 6, StudentId = "user-003", CourseCode = "SDEV2301", Semester = "2025-Fall", Grade = "A-", Status = EnrollmentStatus.Completed, EnrolledAt = new DateTime(2025, 9, 2) },
        new() { Id = 7, StudentId = "user-001", CourseCode = "COMM1173", Semester = "2025-Fall", Grade = "B", Status = EnrollmentStatus.Completed, EnrolledAt = new DateTime(2025, 9, 2) },
        new() { Id = 8, StudentId = "user-002", CourseCode = "PHYS1150", Semester = "2026-Winter", Grade = "", Status = EnrollmentStatus.Withdrawn, EnrolledAt = new DateTime(2026, 1, 6) }
    ];
}
