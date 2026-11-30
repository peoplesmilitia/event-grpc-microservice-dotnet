using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Data;
using SecureServices.GrpcServer.Entities;
using SecureServices.Shared.Protos;
using System.Net.NetworkInformation;

namespace SecureServices.GrpcServer.Services.StudentRecord;

/// <summary>
/// Team member 2: StudentRecordService -- manages enrollment records and grades.
/// Authorization: Custom "RecordsAccess" policy (handler in Authorization/RecordsAccessHandler.cs).
///
/// TODO: Override both RPC methods. Requirements: Steps 3 and 5 on your service page (Lab-02-Service-Student-Record.md).
/// </summary>
// TODO: Add your [Authorize] policy attribute here. Requirements: Step 4 on your service page (Lab-02-Service-Student-Record.md).
[Authorize(Policy = "RecordsAccess")]
public class StudentRecordGrpcService : StudentRecordService.StudentRecordServiceBase
{
    private readonly StudentRecordRepository _repository;

    // Pre-built on purpose, do not change: every test creates this service with
    // new StudentRecordGrpcService(new StudentRecordRepository()), and all five services' tests compile as
    // one project, so a missing or changed constructor stops every team member's tests.
    public StudentRecordGrpcService(StudentRecordRepository repository)
    {
        _repository = repository;
    }

    // TODO: Implement GetStudentRecord. Requirements: Step 3 on your service page (Lab-02-Service-Student-Record.md).
    public override Task<StudentRecordResponse> GetStudentRecord(GetStudentRecordRequest request, ServerCallContext context)
    {
        var record = _repository.StudentRecords.FirstOrDefault(x => x.Id == request.Id);
        if (record is null)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, $"Product {request.Id} was not found"));
        }
        Entities.EnrollmentStatus status = record.Status;
        return Task.FromResult(new StudentRecordResponse 
        {
            Id = record.Id,
            StudentId = record.StudentId,
            CourseCode = record.CourseCode,
            Semester = record.Semester,
            Grade = record.Grade,
            Status = (Shared.Protos.EnrollmentStatus)status,
            EnrolledAt = record.EnrolledAt.ToString(),
        });
    }
    // TODO: Implement StreamStudentRecords. Requirements: Step 5 on your service page (Lab-02-Service-Student-Record.md).
    public override async Task StreamStudentRecords(
        StreamStudentRecordsRequest request,
        IServerStreamWriter<StudentRecordResponse> responseStream,
        ServerCallContext context )
    {
        var records = _repository.StudentRecords.Where(r => string.IsNullOrEmpty(request.StudentId) || r.StudentId == request.StudentId);
        try
        {

            foreach (var record in records)
            {
                if (context.CancellationToken.IsCancellationRequested)
                    break;
                await responseStream.WriteAsync(new StudentRecordResponse
                {
                    Id = record.Id,
                    StudentId = record.StudentId,
                    CourseCode = record.CourseCode,
                    Semester = record.Semester,
                    Grade = record.Grade,
                    Status = (Shared.Protos.EnrollmentStatus)record.Status,
                    EnrolledAt = record.EnrolledAt.ToString(),
                });

                await Task.Delay(1000, context.CancellationToken);
            }
        }
        catch (OperationCanceledException) 
        {
            
        }
    }
}
