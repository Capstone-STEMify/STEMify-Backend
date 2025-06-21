using Business.Models.Answer;

namespace Business.Models.Question
{
    public class QuestionResponse
    {
        public int Id { get; set; }
        public string QuestionType { get; set; }
        public string Content { get; set; }
        public int OrderIndex { get; set; }
        public int QuizId { get; set; }

        public IEnumerable<AnswerResponse> Answers { get; set; } = [];
    }
}
