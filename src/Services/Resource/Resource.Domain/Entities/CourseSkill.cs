namespace Resource.Domain.Entities
{
    public class CourseSkill
    {
        public int CourseId { get; set; }
        public int SkillId { get; set; }

        public virtual Course Course { get; set; }
        public virtual Skill Skill { get; set; }
    }
}
