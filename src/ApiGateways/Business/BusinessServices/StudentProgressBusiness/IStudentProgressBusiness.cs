using Business.Models.StudentProgress;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.StudentProgressBusiness
{
    public interface IStudentProgressBusiness
    {
        Task<StudentLessonProgressResponse> CreateLessonProgressAsync(StudentLessonProgressCreateRequest request);
        Task<StudentSectionProgressResponse> CreateSectionProgressAsync(StudentSectionProgressCreateRequest request);
        Task<PageList<StudentLessonProgressResponse>> GetPagedLessonProgressAsycn(int enrollmentId);
        Task<PageList<StudentSectionProgressResponse>> GetPagedSectionProgressAsycn(int lessonProgressId);

    }
}
