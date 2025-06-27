using Business.Models.StudentProgress;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.StudentProgressBusiness
{
    public interface IStudentProgressBusiness
    {
        Task<StudentLessonProgressResponse> CreateLessonProgressAsync(int enrollmentId, int lessonId);
        Task<StudentSectionProgressResponse> CreateSectionProgressAsync(int lessonProgressId, int sectionId);
        Task<PageList<StudentLessonProgressResponse>> GetPagedLessonProgressAsycn(int enrollmentId);
        Task<PageList<StudentSectionProgressResponse>> GetPagedSectionProgressAsycn(int lessonProgressId);

    }
}
