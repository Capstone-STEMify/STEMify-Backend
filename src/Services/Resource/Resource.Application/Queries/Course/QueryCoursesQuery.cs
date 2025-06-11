using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Course
{
    public class QueryCoursesQuery : IRequest<CourseList>
    {
        public ListCoursesRequest Request { get; }

        public QueryCoursesQuery(ListCoursesRequest request)
        {
            Request = request;
        }
    }
}