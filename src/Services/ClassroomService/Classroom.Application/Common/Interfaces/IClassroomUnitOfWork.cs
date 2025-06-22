using Classroom.Application.Common.Interfaces.Repositories;
using Contracts.Abstractions.Persistence.EfCore;

namespace Classroom.Application.Common.Interfaces
{
    public interface IClassroomUnitOfWork : IEfUnitOfWork
    {
        IAnnoucementRepository Annoucements { get; }
        IClassroomRepository Classrooms { get; }
        IEnrollmentRepository Enrollments { get; }
        IStudentRepository Students { get; }
        ICourseRepository Courses { get; }
        IClassroomResourceRepository ClassroomResources { get; }
    }
}
