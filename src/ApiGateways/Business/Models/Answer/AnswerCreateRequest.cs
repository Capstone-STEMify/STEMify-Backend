namespace Business.Models.Answer
{
    public class AnswerCreateRequest
    {
        public string Content { get; set; }
        public bool IsCorrect { get; set; }
        public int QuestionId { get; set; }
    }
}
