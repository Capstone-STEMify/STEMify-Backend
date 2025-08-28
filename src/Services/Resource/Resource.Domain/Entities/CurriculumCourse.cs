namespace Resource.Domain.Entities
{
    public class CurriculumCourse
    {
        public int CourseId { get; set; }

        public int CurriculumId { get; set; }

        public virtual Course Course { get; set; }
        public virtual Curriculum Curriculum { get; set; }
    }
}
