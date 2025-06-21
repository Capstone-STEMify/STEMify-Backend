using Resource.Application.Models.Answer;
using Resource.Domain.Enums;

namespace Resource.Application.Models.Question
{
    public class QuestionResponse
    {
        public int Id { get; set; }
        public QuestionType QuestionType { get; set; }
        public string Content { get; set; }
        public int OrderIndex { get; set; }
        public int QuizId { get; set; }

        public List<AnswerResponse> Answers { get; set; } = new List<AnswerResponse>();
    }
}
