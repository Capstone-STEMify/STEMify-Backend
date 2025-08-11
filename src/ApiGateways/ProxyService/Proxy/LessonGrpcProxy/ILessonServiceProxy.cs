using Shared.Protos.Resource;

namespace ProxyService.Proxy.LessonGrpcProxy
{
    public interface ILessonServiceProxy
    {
        Task<LessonResponse> GetLessonByIdAsync(int lessonId);
        Task<LessonResponse> CreateLessonAsync(CreateLessonRequest request);
        Task<LessonResponse> UpdateLessonAsync(UpdateLessonRequest request);
        Task DeleteLessonAsync(int lessonId);
        Task<LessonList> GetAllLessonsAsync();
        Task<PagedLessonList> GetPagedLessonList(QueryLessonsRequest request);
        Task UpdateLessonsOrderAsync(UpdateLessonsOrderRequest request);
    }
}
