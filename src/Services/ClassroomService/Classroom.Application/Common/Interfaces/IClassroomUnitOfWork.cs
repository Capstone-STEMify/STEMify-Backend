using Classroom.Application.Common.Interfaces.Repositories;
using Contracts.Abstractions.Persistence.EfCore;

namespace Classroom.Application.Common.Interfaces
{
    public interface IClassroomUnitOfWork : IEfUnitOfWork
    {
        IAnnoucementRepository Annoucements { get; }
        IClassroomRepository Classrooms { get; }
        IEnrollmentRepository Enrollments { get; }
        IClassroomResourceRepository ClassroomResources { get; }
        ILessonProgressRepository LessonProgress { get; }
        ISectionProgressRepository SectionProgress { get; }

    }
}
