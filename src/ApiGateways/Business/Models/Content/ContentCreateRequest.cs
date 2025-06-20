namespace Business.Models.Content
{
    public class ContentCreateRequest
    {
        public string ContentName { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public int SectionId { get; set; }
    }
}
