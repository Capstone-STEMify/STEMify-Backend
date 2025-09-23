using Contracts.Domains;
using Resource.Domain.Enums;
using System.Numerics;

namespace Resource.Domain.Entities
{
    public class LessonAsset : EntityBase<int>
    {
        public int LessonId { get; set; }
        public AssetType Type { get; set; }
        public string AssetUrl { get; set; } = string.Empty;
        public string PublicId { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public long Size { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public int? Duration { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<LessonAssetTag> LessonAssetTags { get; set; } = [];
    }
}
