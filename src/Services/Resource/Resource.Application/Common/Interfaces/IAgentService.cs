namespace Resource.Application.Common.Interfaces
{
    public interface IAgentService
    {
        Task<string> GenerateCourseRecommendationsAsync(string userPrompt, string courses);
        Task<string> AnswerGeneralStemQuestionAsync(string userPrompt);
    }
}
