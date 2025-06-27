namespace Classroom.Application.Common.Interfaces.Grpc
{
    public interface IGrpcLessonClient
    {
        Task<IReadOnlyList<int>> GetSectionsByLessonIdAsync(int lessonId);
    }
}
