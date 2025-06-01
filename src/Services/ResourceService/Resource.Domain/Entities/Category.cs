namespace Resource.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Slug { get; set; }
        public int SectionId { get; set; }

        public virtual ICollection<CourseCategory> CourseCategories { get; set; }
    }
}
