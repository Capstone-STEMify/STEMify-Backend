namespace Classroom.Application.Models.EnrollmentModels
{
    public class CourseEnrollmentModel
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public string? Description { get; set; }
        public int Duration { get; set; } = 0;
        public string AgeRangeLabel { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? FinalScore { get; set; }
}
}
