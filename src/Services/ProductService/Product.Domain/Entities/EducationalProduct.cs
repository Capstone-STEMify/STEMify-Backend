using Product.Domain.Enums;

namespace Product.Domain.Entities
{
    public class EducationalProduct : Product
    {
        public int ResourceId { get; set; }
        public ResourceType ResourceType { get; set; } 
        public decimal Price { get; set; }
        public EducationalProductStatus Status { get; set; } = EducationalProductStatus.Draft;
        public List<int> SkillIds { get; set; } = [];
        public List<int> TopicIds { get; set; } = [];
        public int AgeRangeId { get; set; }
    }
}
