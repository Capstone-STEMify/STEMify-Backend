using Business.Models.StudentProgress;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.StudentProgressProxy;
using Shared.Protos.Classroom;
using Shared.Helper;

namespace Business.BusinessServices.StudentProgressBusiness
{
    public class StudentProgressBusiness : IStudentProgressBusiness
    {
        private readonly IStudentProgressServiceProxy _studentProgressServiceProxy;
        private readonly ILogger<StudentProgressBusiness> _logger;
        public StudentProgressBusiness(IStudentProgressServiceProxy studentProgressServiceProxy, ILogger<StudentProgressBusiness> logger)
        {
            _studentProgressServiceProxy = studentProgressServiceProxy;
            _logger = logger;
        }
        public async Task<StudentLessonProgressResponse> CreateLessonProgressAsync(StudentLessonProgressCreateRequest request)
        {
            var GrpcRequest = new CreateLessonProgressRequest
            {
                EnrollmentId = request.EnrollmentId,
                LessonId = request.LessonId,
            };
            var result = await _studentProgressServiceProxy.CreateLessonProgressAsync(GrpcRequest);
            _logger.LogInformation("Created lesson progress {Id}.", result.LessonProgress.Id);
            var response = new StudentLessonProgressResponse
            {
                Id = result.LessonProgress.Id,
                LessonId = result.LessonProgress.LessonId,
                Status = result.LessonProgress.Status,
                CompletedAt = result.LessonProgress.CompletedAt?.ToDateTimeUtc()
            };
            return response;
        }

        public async Task<StudentSectionProgressResponse> CreateSectionProgressAsync(StudentSectionProgressCreateRequest request)
        {
            var GrpcRequest = new CreateSectionProgressRequest
            {
                LessonProgressId = request.LessonProgressId,
                SectionId = request.SectionId,
            };
            var result = await _studentProgressServiceProxy.CreateSectionProgressAsync(GrpcRequest);
            _logger.LogInformation("Created section progress {Id}.", result.SectionProgress.Id);

            var response = new StudentSectionProgressResponse
            {
                Id = result.SectionProgress.Id,
                SectionId = result.SectionProgress.SectionId,
                Status = result.SectionProgress.Status,
                CompletedAt = result.SectionProgress.CompletedAt?.ToDateTimeUtc()
            };
            return response;
        }

        public async Task<PageList<StudentLessonProgressResponse>> GetPagedLessonProgressAsycn(int enrollmentId)
        {
            var request = new GetLessonProgressRequest
            {
                EnrollmentId = enrollmentId
            };
            var result = await _studentProgressServiceProxy.GetPagedLessonProgressAsync(request);
            _logger.LogInformation("Retrieved {count} lesson progress for enrollment {EnrollmentId}.", result.TotalCount, enrollmentId);
            
            var lessonProgressList = result.LessonProgress.Select(lp => new StudentLessonProgressResponse
            {
                Id = lp.Id,
                LessonId = lp.LessonId,
                Status = lp.Status,
                CompletedAt = lp.CompletedAt?.ToDateTimeUtc()
            }).ToList();

            var response = new PageList<StudentLessonProgressResponse>(
                lessonProgressList,
                result.TotalCount,
                result.PageNumber,
                result.PageSize
            );
            return response;
        }

        public async Task<PageList<StudentSectionProgressResponse>> GetPagedSectionProgressAsycn(int lessonProgressId)
        {
            var request = new GetSectionProgressRequest
            {
                LessonProgressId = lessonProgressId
            };
            var result = await _studentProgressServiceProxy.GetPagedSectionProgressAsync(request);
            _logger.LogInformation("Retrieved {count} section progress for lesson progress {id}.", result.TotalCount, lessonProgressId);

            var sectionProgressList = result.SectionProgress.Select(lp => new StudentSectionProgressResponse
            {
                Id = lp.Id,
                SectionId = lp.SectionId,
                Status = lp.Status,
                CompletedAt = lp.CompletedAt?.ToDateTimeUtc()
            }).ToList();

            var response = new PageList<StudentSectionProgressResponse>(
                sectionProgressList,
                result.TotalCount,
                result.PageNumber,
                result.PageSize
            );
            return response;
        }
    }
}
