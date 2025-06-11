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
            try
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
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"CreateCourse failed: {ex.Message}"));
            }
        }

        public override async Task<Course> GetCourse(GetCourseRequest request, ServerCallContext context)
        {
            try
            {
                var query = new GetCourseByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(new Status(StatusCode.NotFound, $"Course with ID {request.Id} not found."));

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"GetCourse failed: {ex.Message}"));
            }
        }

        public override async Task<Course> UpdateCourse(UpdateCourseRequest request, ServerCallContext context)
        {
            try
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
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"UpdateCourse failed: {ex.Message}"));
            }
        }

        public override async Task<Empty> DeleteCourse(DeleteCourseRequest request, ServerCallContext context)
        {
            try
            {
                var command = new DeleteCourseCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"DeleteCourse failed: {ex.Message}"));
            }
        }

        public override async Task<CourseList> ListCourses(Empty request, ServerCallContext context)
        {
            try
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
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"ListCourses failed: {ex.Message}"));
            }
        }

        public override async Task<CourseList> QueryCourses(ListCoursesRequest request, ServerCallContext context)
        {
            try
            {
                var query = new QueryCoursesQuery(request);
                var result = await _mediator.Send(query);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"QueryCourses failed: {ex.Message}"));
            }
        }
    }
}