using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Enums;
using Microsoft.Extensions.Logging;
using Shared.Protos.Resource;

namespace Classroom.Infrastructure.Services.Grpc
{
    public class GrpcUserClient : IGrpcUserClient
    {
        private readonly ILogger<GrpcUserClient> _logger;
        private readonly CourseService.CourseServiceClient _client;

        public GrpcUserClient(ILogger<GrpcUserClient> logger,
            CourseService.CourseServiceClient client)
        {
            _logger = logger;
            _client = client;
        }
        public async Task<UserModel> GetUserByIdAsync(Guid id)
        {
            _logger.LogInformation("Calling GRPC Service to get user by id: {id}", id);

            //var request = new GetCourseRequest { Id = courseId };
            //var response = await _client.GetCourseAsync(request);

            //if (response == null)
            //{
            //    _logger.LogWarning("No user found for id: {id}", courseId);
            //    throw new NotFoundException("No user found");
            //}

            _logger.LogInformation("Returning fake user data for testing, user id: {id}", id);

            // Fake user data
            var fakeUser = new UserModel
            {
                Id = id,
                Name = "Test User",
                Email = "test.user@example.com",
                Role = UserRole.Student,
            };

            return await Task.FromResult(fakeUser);
        }
    }
}
