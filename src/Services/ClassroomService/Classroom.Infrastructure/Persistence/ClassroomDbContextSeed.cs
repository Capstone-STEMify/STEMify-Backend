using Classroom.Domain.Constants;
using Contracts.Abstractions.Services;
using Infrastructure.Common;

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
            var rootPath = AppCts.AbsoluteProjectPath;
            // seed data if the database is empty
            await new JsonDataSeeder<Domain.Entities.Student, ClassroomDbContext>(
                _fileReader,
                _dbContext
            )
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.StudentPath)
                .SeedAsync();
            await new JsonDataSeeder<Domain.Entities.Teacher, ClassroomDbContext>(
                _fileReader,
                _dbContext
            )
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.TeacherPath)
                .SeedAsync();
            await new JsonDataSeeder<Domain.Entities.Classroom, ClassroomDbContext>(
                _fileReader,
                _dbContext
            )
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.ClassroomPath)
                .SeedAsync();
            await new JsonDataSeeder<Domain.Entities.ClassroomResource, ClassroomDbContext>(
                _fileReader,
                _dbContext
            )
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.ClassroomResourcePath)
                .SeedAsync();
            await new JsonDataSeeder<Domain.Entities.Annoucement, ClassroomDbContext>(
                _fileReader,
                _dbContext
            )
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.AnnouncementPath)
                .SeedAsync();
        }
    }
}
