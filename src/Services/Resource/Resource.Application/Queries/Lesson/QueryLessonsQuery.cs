using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Lesson
{
    public class QueryLessonsQuery : IRequest<PagedLessonList>
    {
        public string Search { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string OrderBy { get; set; }
        public int? CourseId { get; set; }
        public string? CreatedByUserId { get; set; }
        public Resource.Domain.Enums.LessonStatus? Status { get; set; }
        public int? Duration { get; set; }
    }
}
