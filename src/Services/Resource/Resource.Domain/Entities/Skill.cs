using Contracts.Domains;
using System.ComponentModel.DataAnnotations;

namespace Resource.Domain.Entities
{
    public class Skill : EntityBase<int>
    {
        [Required]
        [StringLength(100)]
        public string SkillName { get; set; }
        public string IconUrl { get; set; }
        public string Description { get; set; }

        public virtual ICollection<CourseSkill> CourseSkills { get; set; }
    }
}
