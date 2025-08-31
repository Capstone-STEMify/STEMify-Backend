namespace Resource.Domain.Entities
{
    public class CurriculumKit
    {
        public int KitId { get; set; }
        public int CurriculumId { get; set; }

        public virtual Kit Kit { get; set; }
        public virtual Curriculum Curriculum { get; set; }
    }
}
