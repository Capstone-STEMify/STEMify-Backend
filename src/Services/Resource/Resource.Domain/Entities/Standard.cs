namespace Resource.Domain.Entities
{
    public class Standard
    {
        public int Id { get; set; }
        public string StandardName { get; set; }

        public virtual ICollection<CourseStandard> CourseStandards { get; set; }
    }
}
