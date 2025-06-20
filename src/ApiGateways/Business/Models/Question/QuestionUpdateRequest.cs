using Shared.Enums;

namespace Business.Models.Question
{
    public class QuestionUpdateRequest
    {
        public QuestionType QuestionType { get; set; }
        public string Content { get; set; }
        public int OrderIndex { get; set; }
    }
}
