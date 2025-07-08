using Classroom.Application.Common.Interfaces.Repositories;
using Classroom.Domain.Entities;
using Infrastructure.Abstractions.Persistence.EfCore;
using Sieve.Services;

namespace Classroom.Infrastructure.Persistence.Repositories
{
    public class ClassroomResourceRepository
        : EfRepositoryBase<ClassroomDbContext, ClassroomResource, int>,
            IClassroomResourceRepository
    {
        public ClassroomResourceRepository(
            ClassroomDbContext context,
            ISieveProcessor sieveProcessor
        )
            : base(context, sieveProcessor) { }
    }
}
