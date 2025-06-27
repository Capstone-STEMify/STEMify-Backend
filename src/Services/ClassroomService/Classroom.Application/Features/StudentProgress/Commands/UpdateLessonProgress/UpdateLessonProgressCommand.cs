using Classroom.Application.Models.ProgressModels;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Commands.UpdateLessonProgress
{
    public class UpdateLessonProgressCommand : IRequest<StudentLessonProgressModel>
    {
        public int EnrollmentId { get; set; }
        public int LessonId { get; set; }
    }
}
