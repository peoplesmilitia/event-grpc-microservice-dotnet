using SecureServices.GrpcServer.Services.Course;
using SecureServices.Shared.Protos;
using SecureServices.Tests;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Text;


namespace SecureServices.StudentTests.Course
{
    public class CourseServiceTests
    {
        [Fact]
        public async Task GetCourse_WithInvalidId_ThrowsNotFound()
        {
            //Arrange
            var service = new CourseGrpcService(new CourseRepository());
            var context = TestHelpers.CreateMockCallContext();
            var request = new GetCourseRequest { Id = -1 };

            //Act/Assert
            await Assert.ThrowsAsync<RpcException>(
                async () => await service.GetCourse(request, context));

        }
    }
}
