namespace Classroom.Application.Models.EnrollmentModels
{
    public class EnrollmentModel
    {
        public int Id { get; set; }
        public Guid StudentId { get; set; }
        public DateTime EnrolledAt { get; set; }
        public string Status { get; set; }

    }
}
