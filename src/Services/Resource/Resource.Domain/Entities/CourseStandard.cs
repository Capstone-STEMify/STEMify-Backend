namespace Resource.Domain.Entities
{
    public class CourseStandard
    {
        public int CourseId { get; set; }
        public int StandardId { get; set; }

        public virtual Course Course { get; set; }
        public virtual Standard Standard { get; set; }
    }
}
