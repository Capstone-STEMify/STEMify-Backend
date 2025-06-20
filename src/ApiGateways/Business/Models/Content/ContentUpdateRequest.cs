using Shared.Enums;

namespace Business.Models.Content
{
    public class ContentUpdateRequest
    {
        public ContentType ContentType { get; set; }
        public string ContentName { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public ContentStatus Status { get; set; }
    }
}
