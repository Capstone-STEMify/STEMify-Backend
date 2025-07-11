using Classroom.Application.Models.ProgressModels;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Commands.UpdateSectionProgress
{
    public class UpdateSectionProgressCommand : IRequest<StudentSectionProgressModel>
    {
        public int EnrollmentId { get; set; }
        public int LessonId { get; set; }
        public int SectionId { get; set; }

        public UpdateSectionProgressCommand(int enrollmentId, int lessonId, int sectionId)
        {
            EnrollmentId = enrollmentId;
            LessonId = lessonId;
            SectionId = sectionId;
        }
    }
}
