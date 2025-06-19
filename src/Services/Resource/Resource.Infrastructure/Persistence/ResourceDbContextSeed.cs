using Contracts.Abstractions.Services;
using Infrastructure.Common;
using Resource.Domain.Constants;
using Resource.Domain.Entities;

namespace Resource.Infrastructure.Persistence
{
    public class ResourceDbContextSeed
    {
        private readonly ResourceDbContext _dbContext;
        private readonly IFileReader _fileReader;

        public ResourceDbContextSeed(ResourceDbContext dbContext, IFileReader fileReader)
        {
            _dbContext = dbContext;
            _fileReader = fileReader;
        }

        public async Task SeedAsync()
        {
            var rootPath = AppCts.AbsoluteProjectPath;

            await new JsonDataSeeder<Course, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.CoursePath)
                .SeedAsync();

            await new JsonDataSeeder<AgeRange, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.AgeRangePath)
                .SeedAsync();

            await new JsonDataSeeder<Category, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.CategoryPath)
                .SeedAsync();

            await new JsonDataSeeder<Skill, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.SkillPath)
                .SeedAsync();

            await new JsonDataSeeder<Standard, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.StandardPath)
                .SeedAsync();

            await new JsonDataSeeder<CourseAgeRange, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.CourseAgeRangePath)
                .SeedAsync();

            await new JsonDataSeeder<CourseCategory, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.CourseCategoryPath)
                .SeedAsync();

            await new JsonDataSeeder<CourseSkill, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.CourseSkillPath)
                .SeedAsync();

            await new JsonDataSeeder<CourseStandard, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.CourseStandardPath)
                .SeedAsync();

            await new JsonDataSeeder<Lesson, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.LessonPath)
                .SeedAsync();

            await new JsonDataSeeder<Section, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.SectionPath)
                .SeedAsync();

            await new JsonDataSeeder<Content, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.ContentPath)
                .SeedAsync();

            await new JsonDataSeeder<Quiz, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.QuizPath)
                .SeedAsync();

            await new JsonDataSeeder<Question, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.QuestionPath)
                .SeedAsync();

            await new JsonDataSeeder<Answer, ResourceDbContext>(_fileReader, _dbContext)
                .AddRelativeFilePath(rootPath, AppCts.SeederRelativePath.AnswerPath)
                .SeedAsync();
        }
    }
}
