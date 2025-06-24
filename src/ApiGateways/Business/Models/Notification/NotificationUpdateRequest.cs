namespace Business.Models.Notification
{
    public class NotificationUpdateRequest
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public string ClickUrl { get; set; }
    }
}
