namespace Resource.Domain.Entities
{
    public class Skill
    {
        public int Id { get; set; }
        public string SkillName { get; set; }
        public string IconUrl { get; set; }
        public string Description { get; set; }

        public virtual ICollection<CourseSkill> CourseSkills { get; set; }
    }
}
