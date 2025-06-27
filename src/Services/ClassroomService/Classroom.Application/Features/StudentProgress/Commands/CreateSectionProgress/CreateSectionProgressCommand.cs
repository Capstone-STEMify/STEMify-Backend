using Classroom.Application.Models.ProgressModels;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateSectionProgress
{
    public class CreateSectionProgressCommand : IRequest<StudentSectionProgressModel>
    {
        public int LessonProgressId { get; set; }
        public int SectionId { get; set; }
        public CreateSectionProgressCommand(int lessonProgressId, int sectionId)
        {
            LessonProgressId = lessonProgressId;
            SectionId = sectionId;
        }
    }
}
