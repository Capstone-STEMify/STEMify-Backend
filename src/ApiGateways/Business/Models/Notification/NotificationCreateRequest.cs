namespace Business.Models.Notification
{
    public class NotificationCreateRequest
    {
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string ClickUrl { get; set; }
    }
}
