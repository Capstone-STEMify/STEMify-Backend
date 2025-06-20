namespace Business.Models.Quiz
{
    public class QuizResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public double TotalMarks { get; set; }
        public double PassingMarks { get; set; }
        public int Duration { get; set; }
        public string CreatedByUserId { get; set; }
        public string Status { get; set; }
        public int SectionId { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }

        public IEnumerable<int> Questions { get; set; } = [];
    }
}
