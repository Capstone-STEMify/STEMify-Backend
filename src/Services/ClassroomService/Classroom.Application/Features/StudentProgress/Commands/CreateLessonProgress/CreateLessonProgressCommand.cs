using Classroom.Application.Models.ProgressModels;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateLessonProgress
{
    public class CreateLessonProgressCommand : IRequest<StudentLessonProgressModel>
    {
        public int EnrollmentId { get; set; }
        public int LessonId { get; set; }
    }
}
