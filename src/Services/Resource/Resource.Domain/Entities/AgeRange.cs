namespace Resource.Domain.Entities
{
    public class AgeRange
    {
        public int Id { get; set; }
        public string AgeRangeLabel { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }

        public virtual ICollection<CourseAgeRange> CourseAgeRanges { get; set; }
    }
}
