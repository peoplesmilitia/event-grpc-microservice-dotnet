using Grpc.Core;
using SecureServices.GrpcServer.Services.StudentRecord;
using SecureServices.Shared.Protos;
using SecureServices.Tests;
using System;
using System.Collections.Generic;
using System.Text;

namespace SecureServices.StudentTests.StudentRecords
{
    public class StudentRecordsServiceTest
    {
        [Fact]
        public async Task GetStudentRecord_WithSeededId_ReturnsThatRow()
        {
            //Arrange
            var repository = new StudentRecordRepository();
            var service = new StudentRecordGrpcService(repository);
            var context = TestHelpers.CreateMockCallContext();
            var request = new GetStudentRecordRequest { Id = 1 };

            var result =  await service.GetStudentRecord(request, context);
            Assert.Equal(1, result.Id);
        }
        [Fact]
        public async Task GetStudentRecord_WithNonExistentId_ThrowsNotFound()
        {
            // Arrange
            var repository = new StudentRecordRepository();
            var service = new StudentRecordGrpcService(repository);
            var context = TestHelpers.CreateMockCallContext();
            var request = new GetStudentRecordRequest { Id = 99999 };

            // Act
            var ex = await Assert.ThrowsAsync<RpcException>(
                () => service.GetStudentRecord(request, context));

            // Assert
            Assert.Equal(StatusCode.NotFound, ex.StatusCode);
        }
    }
}
 