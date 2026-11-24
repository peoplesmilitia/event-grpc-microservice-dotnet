using SecureServices.GrpcServer.Services.Course;
using SecureServices.Shared.Protos;
using SecureServices.Tests;
using Grpc.Core;

namespace SecureServices.StudentTests.Course
{
    public class CourseServiceTests
    {
        [Fact]
        public async Task GetCourse_WithSeededId_ReturnsThatRow()
        {
            //Arrange
            var service = new CourseGrpcService(new CourseRepository());
            var context = TestHelpers.CreateMockCallContext();
            var request = new GetCourseRequest { Id = 1 };

            var retrievedCourse = await service.GetCourse(request, context);

            //Act/Assert
            Assert.Equal(1, retrievedCourse.Id);
        }
        [Fact]
        public async Task GetCourse_WithNonExistentId_ThrowsNotFound()
        {
            //Arrange
            var service = new CourseGrpcService(new CourseRepository());
            var context = TestHelpers.CreateMockCallContext();
            var request = new GetCourseRequest { Id = -1 };

            //Act/Assert
            await Assert.ThrowsAsync<RpcException>(
                async () => await service.GetCourse(request, context));

        }
        [Fact]
        public async Task StreamCourses_WithNoFilter_WritesEverySeededRow()
        {
            //Arrange
            var repository = new CourseRepository();
            var service = new CourseGrpcService(repository);
            var context = TestHelpers.CreateMockCallContext();
            var request = new StreamCoursesRequest { };
            var responseStream = new TestServerStreamWriter<CourseResponse>();

            //Act
            await service.StreamCourses(request, responseStream, context);

            //Assert
            Assert.Equal(repository.Courses.Count, responseStream.Messages.Count);
        }
        [Fact]
        public async Task StreamCourses_WithDepartmentFilter_WritesOnlyMatchingRows()
        {
            //Arrange
            var repository = new CourseRepository();
            var service = new CourseGrpcService(repository);
            var context = TestHelpers.CreateMockCallContext();
            var request = new StreamCoursesRequest { Department = "DMIT" };
            var responseStream = new TestServerStreamWriter<CourseResponse>();

            var filteredRepository = repository.Courses.Where(c => c.Department == "DMIT").ToList();

            //Act
            await service.StreamCourses(request, responseStream, context);

            //Assert
            Assert.Equal(filteredRepository.Count, responseStream.Messages.Count);
        }
    }
}
