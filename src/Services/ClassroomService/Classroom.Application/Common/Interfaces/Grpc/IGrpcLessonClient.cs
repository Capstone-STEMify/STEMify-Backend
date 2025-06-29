using Classroom.Application.Models.ClassroomModels;

namespace Classroom.Application.Common.Interfaces.Grpc
{
    public interface IGrpcLessonClient
    {
        Task<LessonModel> GetLessonByIdAsync(int lessonId);
    }
}
