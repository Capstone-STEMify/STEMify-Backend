using Shared.Enums;

namespace Business.Models.Quiz
{
    public class QuizUpdateRequest
    {
        public string Title { get; set; }
        public double TotalMarks { get; set; }
        public double PassingMarks { get; set; }
        public int Duration { get; set; }
        public QuizStatus Status { get; set; }
    }
}
