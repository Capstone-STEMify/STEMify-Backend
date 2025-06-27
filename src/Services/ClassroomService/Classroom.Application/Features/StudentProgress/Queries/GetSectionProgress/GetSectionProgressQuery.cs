using Classroom.Application.Models.ProgressModels;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Queries.GetSectionProgress
{
    public class GetSectionProgressQuery : IRequest<PageList<StudentSectionProgressModel>>
    {
        public int LessonProgressId { get; set; }
        public GetSectionProgressQuery(int lessonProgressId)
        {
            LessonProgressId = lessonProgressId;
        }
    }
}
