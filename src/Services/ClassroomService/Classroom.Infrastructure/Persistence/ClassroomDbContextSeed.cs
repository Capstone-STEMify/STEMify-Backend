using Classroom.Application.Interfaces;

namespace Classroom.Infrastructure.Persistence
{
    public class ClassroomDbContextSeed
    {
        private readonly ClassroomDbContext _dbContext;
        private readonly IFileReader _fileReader;
        public ClassroomDbContextSeed(ClassroomDbContext dbContext, IFileReader fileReader)
        {
            _dbContext = dbContext;
            _fileReader = fileReader;
        }
        public async Task SeedAsync()
        {
            // seed data if the database is empty
        }
    }
    
}
