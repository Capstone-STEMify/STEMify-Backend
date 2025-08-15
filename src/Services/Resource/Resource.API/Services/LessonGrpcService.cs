using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Lesson;
using Resource.Application.Commands.Section;
using Resource.Application.Queries.Lesson;
using Shared.Protos.Resource;
using static System.Net.Mime.MediaTypeNames;

namespace Resource.API.Services
{
    public class LessonGrpcService : LessonService.LessonServiceBase
    {
        private readonly IMediator _mediator;

        public LessonGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<LessonResponse> CreateLesson(
            CreateLessonRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new CreateLessonCommand
                {
                    Title = request.Title,
                    ImageBytes = request.Image?.ToByteArray(),
                    Description = request.Description,
                    OrderIndex = request.OrderIndex,
                    CreatedByUserId = request.CreatedByUserId,
                    CourseId = request.CourseId,
                    LearningOutcome = request.LearningOutcome,
                    Requirement = request.Requirement,
                    SkillIds = request.SkillIds.ToList(),
                    TopicIds = request.TopicIds.ToList(),
                    StandardIds = request.StandardIds.ToList(),
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateLesson failed: {ex.Message}")
                );
            }
        }

        public override async Task<LessonResponse> GetLesson(
            GetLessonRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetLessonByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"Lesson with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetLesson failed: {ex.Message}")
                );
            }
        }

        public override async Task<LessonResponse> UpdateLesson(
            UpdateLessonRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateLessonCommand
                {
                    Id = request.Id,
                    Title = request.Title,
                    LearningOutcome = request.LearningOutcome,
                    Requirement = request.Requirements,
                    StandardIds = request.StandardIds.ToList(),
                    SkillIds = request.SkillIds.ToList(),
                    TopicIds = request.TopicIds.ToList(),
                    ImageBytes = request.Image?.ToByteArray(),
                    Description = request.Description,
                    Status = request.Status == LessonStatus.Unknown ? null : request.Status,
                    OrderIndex = request.OrderIndex,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateLesson failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteLesson(
            DeleteLessonRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteLessonCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteLesson failed: {ex.Message}")
                );
            }
        }

        public override async Task<LessonList> ListLessons(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetLessonListQuery());

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListLessons failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedLessonList> QueryLessons(
            QueryLessonsRequest request,
            ServerCallContext context
        )
        {
            try
            {
                Domain.Enums.LessonStatus? status = null;
                if (!string.IsNullOrWhiteSpace(request.Status))
                {
                    if (
                        System.Enum.TryParse<Domain.Enums.LessonStatus>(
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

                var query = new QueryLessonsQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                    CreatedByUserId = request.CreatedByUserId,
                    Status = status,
                    CourseId = request.CourseId,
                    Duration = request.Duration,
                    AgeRangeId = request.AgeRangeId,
                    TopicId = request.TopicId,
                    SkillId = request.SkillId,
                    StandardId = request.StandardId,
                    SortDirection = sortDirection,
                };
                var result = await _mediator.Send(query);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"QueryLessons failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> UpdateLessonsOrder(
            UpdateLessonsOrderRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateLessonsOrderCommand
                {
                    CourseId = request.CourseId,
                    OrderedLessonIds = request.OrderedLessonIds.ToList(),
                };

                await _mediator.Send(command);
                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateLessonsOrder failed: {ex.Message}")
                );
            }
        }
    }
}
