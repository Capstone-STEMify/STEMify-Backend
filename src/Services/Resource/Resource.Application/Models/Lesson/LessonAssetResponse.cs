using Shared.DTOs.Cloudinary;

namespace Resource.Application.Models.Lesson
{
    public class LessonAssetResponse
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public UploadAssetResponse UploadAssetResponse { get; set; } = new UploadAssetResponse();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<string> LessonAssetTags { get; set; } = [];
    }
}
