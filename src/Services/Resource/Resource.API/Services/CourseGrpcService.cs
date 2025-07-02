using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Queries.Course;
using Shared.Protos.Resource;

namespace Resource.API.Services
{
    public class CourseGrpcService : CourseService.CourseServiceBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CourseGrpcService> _logger;

        public CourseGrpcService(IMediator mediator, ILogger<CourseGrpcService> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public override async Task<CourseResponse> CreateCourse(
            CreateCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new CreateCourseCommand
                {
                    Title = request.Title,
                    ImageBytes = request.Image?.ToByteArray(),
                    Slug = request.Slug,
                    Description = request.Description,
                    NumberOfSection = request.NumberOfSection,
                    Duration = request.Duration,
                    Status = request.Status,
                    IsPublic = request.IsPublic,
                    CreatedByUserId = request.CreatedByUserId,
                    AgeRangeId = request.AgeRangeId,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateCourse failed");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<CourseResponse> GetCourse(
            GetCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetCourseByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"Course with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCourse failed for ID {CourseId}", request.Id);
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<CourseResponse> UpdateCourse(
            UpdateCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateCourseCommand
                {
                    Id = request.Id,
                    Title = request.Title,
                    ImageBytes = request.Image?.ToByteArray(),
                    Slug = request.Slug,
                    Description = request.Description,
                    NumberOfSection = request.NumberOfSection,
                    Duration = request.Duration,
                    Status = request.Status,
                    IsPublic = request.IsPublic,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateCourse failed for ID {CourseId}", request.Id);
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteCourse(
            DeleteCourseRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteCourseCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteCourse failed for ID {CourseId}", request.Id);
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteCourse failed: {ex.Message}")
                );
            }
        }

        public override async Task<CourseList> ListCourses(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetCourseListQuery());

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ListCourses failed");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListCourses failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedCourseList> QueryCourses(
            QueryCoursesRequest request,
            ServerCallContext context
        )
        {
            try
            {
                _logger.LogInformation(
                    "🔍 QueryCourses called with Search='{Search}', PageNumber={PageNumber}, PageSize={PageSize}",
                    request.Search,
                    request.PageNumber,
                    request.PageSize
                );

                // 🔧 Enhanced logging for protocol debugging
                _logger.LogInformation(
                    "📡 gRPC Request Details - Protocol: {Protocol}, ContentType: {ContentType}, UserAgent: {UserAgent}",
                    context.RequestHeaders.FirstOrDefault(h => h.Key == ":scheme")?.Value ?? "unknown",
                    context.RequestHeaders.FirstOrDefault(h => h.Key == "content-type")?.Value ?? "unknown",
                    context.RequestHeaders.FirstOrDefault(h => h.Key == "user-agent")?.Value ?? "unknown"
                );

                Domain.Enums.CourseStatus? status = null;
                if (!string.IsNullOrWhiteSpace(request.Status))
                {
                    if (
                        System.Enum.TryParse<Domain.Enums.CourseStatus>(
                            request.Status,
                            true,
                            out var parsedStatus
                        )
                    )
                    {
                        status = parsedStatus;
                    }
                }
                
                Shared.Enums.SortDirection? sortDirection = null;
                if (!string.IsNullOrWhiteSpace(request.SortDirection))
                {
                    if (
                        System.Enum.TryParse<Shared.Enums.SortDirection>(
                            request.SortDirection,
                            true,
                            out var parsedSortDirection
                        )
                    )
                    {
                        sortDirection = parsedSortDirection;
                    }
                }

                var query = new QueryCoursesQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                    CreatedByUserId = request.CreatedByUserId,
                    Status = status,
                    IsPublic = request.IsPublic,
                    AgeRangeId = request.AgeRangeId,
                    Duration = request.Duration,
                    CategoryId = request.CategoryId,
                    SkillId = request.SkillId,
                    StandardId = request.StandardId,
                    SortDirection = sortDirection
                };

                _logger.LogInformation("📤 Sending query to mediator...");
                var result = await _mediator.Send(query);

                _logger.LogInformation(
                    "✅ QueryCourses completed successfully. TotalCount={TotalCount}, PageNumber={PageNumber}",
                    result.TotalCount,
                    result.PageNumber
                );

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ QueryCourses failed for request: {@Request}", request);
                throw new RpcException(
                    new Status(StatusCode.Internal, $"QueryCourses failed: {ex.Message}")
                );
            }
        }
    }
}
