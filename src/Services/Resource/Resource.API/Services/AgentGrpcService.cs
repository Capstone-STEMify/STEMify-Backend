using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Agent;
using Shared.Protos.Agent;
using System.Runtime.CompilerServices;

namespace Resource.API.Services
{
    public class AgentGrpcService : GrpcAgentService.GrpcAgentServiceBase
    {
        private readonly IMediator _mediator;
        public AgentGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async override Task<GenerateMessageResponse> AnswerGeneralStemQuestion(SendMessageRequest request, ServerCallContext context)
        {
            var command = new AnswerGeneralStemQuestionCommand
            {
                UserPrompt = request.UserPrompt
            };
            var result = await _mediator.Send(command);

            return new GenerateMessageResponse
            {
                Message = result
            };

        }
        public async override Task<GenerateMessageResponse> GenerateCourseRecommendation(SendMessageRequest request, ServerCallContext context)
        {
            var command = new GenerateCourseRecommendationCommand
            {
                UserPrompt = request.UserPrompt
            };
            var result = await _mediator.Send(command);

            return new GenerateMessageResponse
            {
                Message = result
            };
        }

        public async override Task<GenerateMessageResponse> SummarizeLesson(SummarizeLessonRequest request, ServerCallContext context)
        {
           var command = new SummaryLessonCommand
           {
               LessonId = request.LessonId
           };
            var result = await _mediator.Send(command);
            return new GenerateMessageResponse
            {
                Message = result
            };
        }
    }
}
