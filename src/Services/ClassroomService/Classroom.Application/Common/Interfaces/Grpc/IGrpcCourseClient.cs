
using Classroom.Domain.Entities;

namespace Classroom.Application.Common.Interfaces.Grpc
{
    public interface IGrpcCourseClient
    {
        Task<Course> GetCourseByIdAsync(int courseId);
    }
}
