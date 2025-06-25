namespace EventBus.Messages
{
    public class EnrollmentCreatedEvent
    {
        public int Id { get; set; }
        public string StudentId { get; set; }
        public int ClassroomId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string ClassroomName { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
    }
}
