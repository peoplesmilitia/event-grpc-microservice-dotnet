using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using SecureServices.GrpcServer.Data;
using SecureServices.Shared.Protos;

namespace SecureServices.GrpcServer.Services.Course;

/// <summary>
/// Team member 1: CourseService -- manages the course catalog.
/// Authorization: custom "CourseAdmin" policy. Your handler checks the "courses:manage" permission.
///
/// TODO: Override both RPC methods. Requirements: Steps 3 and 5 on your service page (Lab-02-Service-Course.md).
/// </summary>
// TODO: Add your [Authorize] policy attribute here. Requirements: Step 4 on your service page (Lab-02-Service-Course.md).
public class CourseGrpcService : CourseService.CourseServiceBase
{
    private readonly CourseRepository _repository;

    // Pre-built on purpose, do not change: every test creates this service with
    // new CourseGrpcService(new CourseRepository()), and all five services' tests compile as
    // one project, so a missing or changed constructor stops every team member's tests.
    public CourseGrpcService(CourseRepository repository)
    {
        _repository = repository;
    }

    // TODO: Implement GetCourse. Requirements: Step 3 on your service page (Lab-02-Service-Course.md).

    // TODO: Implement StreamCourses. Requirements: Step 5 on your service page (Lab-02-Service-Course.md).
}
