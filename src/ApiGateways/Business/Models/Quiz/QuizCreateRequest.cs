namespace Business.Models.Quiz
{
    public class QuizCreateRequest
    {
        public string Title { get; set; }
        public double TotalMarks { get; set; }
        public double PassingMarks { get; set; }
        public int Duration { get; set; }
        public string CreatedByUserId { get; set; }
        public int SectionId { get; set; }
    }
}
