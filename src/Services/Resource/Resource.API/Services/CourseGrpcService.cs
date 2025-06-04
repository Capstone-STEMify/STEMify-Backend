using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Queries.Course;
using Shared.Protos.Resource;
using Google.Protobuf.WellKnownTypes;

namespace Resource.API.Services
{
    public class CourseGrpcService : CourseService.CourseServiceBase
    {
        private readonly IMediator _mediator;

        public CourseGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<Course> CreateCourse(CreateCourseRequest request, ServerCallContext context)
        {
            var command = new CreateCourseCommand
            {
                Title = request.Title,
                ImageUrl = request.ImageUrl,
                Slug = request.Slug,
                Description = request.Description,
                NumberOfSection = request.NumberOfSection,
                Duration = request.Duration,
                Status = request.Status,
                IsPublic = request.IsPublic,
                CreatedByUserId = request.CreatedByUserId
            };

            var result = await _mediator.Send(command);

            return result;
        }

        public override async Task<Course> GetCourse(GetCourseRequest request, ServerCallContext context)
        {
            var query = new GetCourseByIdQuery(request.Id);
            var result = await _mediator.Send(query);

            return result;
        }

        public override async Task<Course> UpdateCourse(UpdateCourseRequest request, ServerCallContext context)
        {
            var command = new UpdateCourseCommand
            {
                Id = request.Id,
                Title = request.Title,
                ImageUrl = request.ImageUrl,
                Slug = request.Slug,
                Description = request.Description,
                NumberOfSection = request.NumberOfSection,
                Duration = request.Duration,
                Status = request.Status,
                IsPublic = request.IsPublic
            };

            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<Empty> DeleteCourse(DeleteCourseRequest request, ServerCallContext context)
        {
            var command = new DeleteCourseCommand { Id = request.Id };
            await _mediator.Send(command);

            return new Empty();
        }

        public override async Task<CourseList> ListCourses(Empty request, ServerCallContext context)
        {
            var result = await _mediator.Send(new GetCourseListQuery());
            var list = new CourseList();
            list.Courses.AddRange(result.Select(course => new Course
            {
                Id = course.Id,
                Title = course.Title,
                ImageUrl = course.ImageUrl,
                Slug = course.Slug,
                Description = course.Description,
                NumberOfSection = course.NumberOfSection,
                Duration = course.Duration,
                Status = course.Status,
                IsPublic = course.IsPublic,
                CreatedByUserId = course.CreatedByUserId
            }));
            return list;
        }
    }
}
