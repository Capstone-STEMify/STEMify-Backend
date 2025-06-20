using Shared.Enums;

namespace Business.Models.Question
{
    public class QuestionCreateRequest
    {
        public QuestionType QuestionType { get; set; }
        public string Content { get; set; }
        public int OrderIndex { get; set; }
        public int QuizId { get; set; }
    }
}
