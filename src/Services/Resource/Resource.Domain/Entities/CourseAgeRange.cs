namespace Resource.Domain.Entities
{
    public class CourseAgeRange
    {
        public int CourseId { get; set; }
        public int AgeRangeId { get; set; }

        public virtual Course Course { get; set; }
        public virtual AgeRange AgeRange { get; set; }
    }
}
