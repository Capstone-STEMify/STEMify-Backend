namespace Business.Models.Course
{
    public class CourseUpdateRequest
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public int AgeRangeId { get; set; }
    }
}
