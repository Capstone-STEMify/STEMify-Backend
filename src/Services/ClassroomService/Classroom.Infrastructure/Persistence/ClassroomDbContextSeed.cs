using Classroom.Application.Interfaces;
using Classroom.Domain.Constants;
using Classroom.Infrastructure.Helpers;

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
            await new JsonDataSeeder<Domain.Entities.Classroom>(_fileReader, _dbContext).AddRelativeFilePath(AppCts.SeederRelativePath.ClassroomPath).SeedAsync();
            await new JsonDataSeeder<Domain.Entities.ClassroomResource>(_fileReader, _dbContext).AddRelativeFilePath(AppCts.SeederRelativePath.ClassroomResourcePath).SeedAsync();
            await new JsonDataSeeder<Domain.Entities.Annoucement>(_fileReader, _dbContext).AddRelativeFilePath(AppCts.SeederRelativePath.AnnouncementPath).SeedAsync();
        }
    }
    
}
