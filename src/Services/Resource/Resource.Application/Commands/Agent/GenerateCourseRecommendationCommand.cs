using MediatR;

namespace Resource.Application.Commands.Agent
{
    public class GenerateCourseRecommendationCommand : IRequest<string>
    {
        public string UserPrompt { get; set; } = string.Empty;
    }
}
