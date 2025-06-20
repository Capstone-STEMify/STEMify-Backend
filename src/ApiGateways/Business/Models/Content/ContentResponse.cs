namespace Business.Models.Content
{
    public class ContentResponse
    {
        public int Id { get; set; }
        public string ContentType { get; set; }
        public string ContentName { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public DateTimeOffset? UploadDate { get; set; }
        public string Status { get; set; }
        public int SectionId { get; set; }
    }
}
