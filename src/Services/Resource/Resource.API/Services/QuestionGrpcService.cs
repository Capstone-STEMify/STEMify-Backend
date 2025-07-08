using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Question;
using Resource.Application.Queries.Question;
using Shared.Protos.Resource;

namespace Resource.API.Services
{
    public class QuestionGrpcService : QuestionService.QuestionServiceBase
    {
        private readonly IMediator _mediator;

        public QuestionGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<QuestionResponse> CreateQuestion(
            CreateQuestionRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new CreateQuestionCommand
                {
                    QuestionType = request.QuestionType,
                    Content = request.Content,
                    OrderIndex = request.OrderIndex,
                    QuizId = request.QuizId,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateQuestion failed: {ex.Message}")
                );
            }
        }

        public override async Task<QuestionResponse> GetQuestion(
            GetQuestionRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetQuestionByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"Question with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetQuestion failed: {ex.Message}")
                );
            }
        }

        public override async Task<QuestionResponse> UpdateQuestion(
            UpdateQuestionRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateQuestionCommand
                {
                    Id = request.Id,
                    QuestionType = request.QuestionType,
                    Content = request.Content,
                    OrderIndex = request.OrderIndex,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateQuestion failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteQuestion(
            DeleteQuestionRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteQuestionCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteQuestion failed: {ex.Message}")
                );
            }
        }

        public override async Task<QuestionList> ListQuestions(
            Empty request,
            ServerCallContext context
        )
        {
            try
            {
                var result = await _mediator.Send(new GetQuestionListQuery());

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListQuestions failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedQuestionList> QueryQuestions(
            QueryQuestionsRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new QueryQuestionsQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                    QuizId = request.QuizId,
                };
                var result = await _mediator.Send(query);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"QueryQuestions failed: {ex.Message}")
                );
            }
        }
    }
}
