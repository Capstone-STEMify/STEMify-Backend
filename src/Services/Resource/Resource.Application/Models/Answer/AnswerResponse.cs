namespace Resource.Application.Models.Answer
{
    public class AnswerResponse
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public bool IsCorrect { get; set; }
        public int QuestionId { get; set; }
    }
}
