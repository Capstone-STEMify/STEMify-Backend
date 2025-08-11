using Business.Models.Lesson;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.LessonBusiness
{
    public interface ILessonBusiness
    {
        Task<LessonResponse> GetLessonByIdAsync(int lessonId);
        Task<List<LessonResponse>> GetAllLessonsAsync();
        Task<LessonResponse> CreateLessonAsync(LessonCreateRequest request);
        Task<LessonResponse> UpdateLessonAsync(int id, LessonUpdateRequest request);
        Task DeleteLessonAsync(int id);
        Task<PageList<LessonResponse>> GetPagedLessonListAsync(LessonParams request);
        Task UpdateLessonsOrderAsync(int courseId, IReadOnlyList<int> orderedLessonIds);
    }
}
