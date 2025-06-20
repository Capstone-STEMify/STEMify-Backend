namespace Business.Models.Course
{
    public class CourseCreateRequest
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public string CreatedByUserId { get; set; }
        public int AgeRangeId { get; set; }
    }
}
