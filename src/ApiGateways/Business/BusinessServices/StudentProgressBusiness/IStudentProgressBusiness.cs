using Business.Models.StudentProgress;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.StudentProgressBusiness
{
    public interface IStudentProgressBusiness
    {
        Task<StudentLessonProgressResponse> UpdateLessonProgressAsync(
            int enrollmentId,
            int lessonId
        );
        Task<StudentSectionProgressResponse> UpdateSectionProgressAsync(
            int enrollmentId,
            int lessonId,
            int sectionId
        );
        Task<PageList<StudentLessonProgressResponse>> GetPagedLessonProgressAsycn(int enrollmentId);
        Task<PageList<StudentSectionProgressResponse>> GetPagedSectionProgressAsycn(
            int enrollmentId,
            int lessonId
        );
    }
}
