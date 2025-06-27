using Classroom.Application.Models.ProgressModels;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Commands.UpdateSectionProgress
{
    public class UpdateSectionProgressCommand : IRequest<StudentSectionProgressModel>
    {
        public int LessonProgressId { get; set; }
        public int SectionId { get; set; }
        public UpdateSectionProgressCommand(int lessonProgressId, int sectionId)
        {
            LessonProgressId = lessonProgressId;
            SectionId = sectionId;
        }
    }
}
