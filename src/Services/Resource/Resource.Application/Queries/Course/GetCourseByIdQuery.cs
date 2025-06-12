using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Course
{
    public class GetCourseByIdQuery : IRequest<CourseResponse>
    {
        public int Id { get; set; }

        public GetCourseByIdQuery(int id)
        {
            Id = id;
        }
    }
}
