using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Quiz;
using Resource.Application.Queries.Quiz;
using Shared.Protos.Resource;

namespace Resource.API.Services
{
    public class QuizGrpcService : QuizService.QuizServiceBase
    {
        private readonly IMediator _mediator;

        public QuizGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<QuizResponse> CreateQuiz(
            CreateQuizRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new CreateQuizCommand
                {
                    Title = request.Title,
                    TotalMarks = request.TotalMarks,
                    PassingMarks = request.PassingMarks,
                    SectionId = request.SectionId,
                    Duration = request.Duration,
                    Status = request.Status,
                    CreatedByUserId = request.CreatedByUserId,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateQuiz failed: {ex.Message}")
                );
            }
        }

        public override async Task<QuizResponse> GetQuiz(
            GetQuizRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetQuizByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"Quiz with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetQuiz failed: {ex.Message}")
                );
            }
        }

        public override async Task<QuizResponse> UpdateQuiz(
            UpdateQuizRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateQuizCommand
                {
                    Id = request.Id,
                    Title = request.Title,
                    TotalMarks = request.TotalMarks,
                    PassingMarks = request.PassingMarks,
                    Duration = request.Duration,
                    Status = request.Status,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateQuiz failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteQuiz(
            DeleteQuizRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteQuizCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteQuiz failed: {ex.Message}")
                );
            }
        }

        public override async Task<QuizList> ListQuizzes(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetQuizListQuery());

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListQuizs failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedQuizList> QueryQuizzes(
            QueryQuizzesRequest request,
            ServerCallContext context
        )
        {
            try
            {
                Domain.Enums.QuizStatus? status = null;
                if (!string.IsNullOrWhiteSpace(request.Status))
                {
                    if (
                        System.Enum.TryParse<Domain.Enums.QuizStatus>(
                            request.Status,
                            true,
                            out var parsedStatus
                        )
                    )
                    {
                        status = parsedStatus;
                    }
                }

                var query = new QueryQuizzesQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                    CreatedByUserId = request.CreatedByUserId,
                    Status = status,
                    SectionId = request.SectionId,
                };
                var result = await _mediator.Send(query);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"QueryQuizs failed: {ex.Message}")
                );
            }
        }
    }
}
